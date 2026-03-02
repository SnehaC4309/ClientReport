using AutoMapper;
using ClientReport.Dtos;
using ClientReport.Entities;
using CsvHelper;
using CsvHelper.Configuration;
using HotChocolate.Language;
using HotChocolate.Resolvers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.VisualBasic;
using OfficeOpenXml;
using OfficeOpenXml.Configuration;
using OfficeOpenXml.Style;
using System.Data;
using System.Formats.Asn1;
using System.Globalization;
using System.Reflection;
using System.Text;



namespace ClientReport
{
    public class ClientReportService : IClientReportService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ClientReportService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task<UploadReportResponseDto> UploadReportAsync(IFormFile file, string scoUserId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file.");

            var clientRecords = new List<ClientDetail>();
            string effectiveScoUserId = scoUserId;
            DateTime reportDate = DateTime.UtcNow;
            UploadReport response = new UploadReport();

            var extension = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension == ".xlsx")
            {
                (clientRecords, effectiveScoUserId, reportDate) = await ReadExcelFileAsync(file, scoUserId);
            }
            else if (extension == ".csv")
            {
                (clientRecords, effectiveScoUserId, reportDate) = await ReadCsvFileAsync(file, scoUserId);
            }
            else
            {
                throw new NotSupportedException("Only .xlsx and .csv files are supported.");
            }

            var existingReport = await _context.UploadReports
                .SingleOrDefaultAsync(r => r.ScoUserId == effectiveScoUserId);

            if (existingReport == null)
            {
                response = await InsertNewReportAsync(file.FileName, clientRecords, effectiveScoUserId, reportDate);
            }
            else
            {
                response = await UpdateExistingReportAsync(existingReport, clientRecords);
            }
            return new UploadReportResponseDto
            {
                Id = response.Id,
                ScoUserId = response.ScoUserId,
                ReportDate = response.ReportDate,
                FileName = response.FileName,
                clientDetailsDtos = _mapper.Map<List<ClientDetailsDto>>(clientRecords)
            };
        }

        public async Task<List<ClientDetail>> GetByScoUserIdAsync(string scoUserId)
        {
            return await _context.ClientDetails
                  .Where(x => x.UploadReport.ScoUserId == scoUserId)
                  .ToListAsync();
        }

        public async Task<ClientDetail> UpdateAsync(int id, ClientDetail input, List<string> providedFields)
        {
            var entity = await _context.ClientDetails.FindAsync(id);

            if (entity == null)
                throw new Exception("Client not found");

            foreach (var field in providedFields)
            {
                var property = typeof(ClientDetail).GetProperty(field);
                if (property == null)
                    continue;

                var newValue = property.GetValue(input);
                property.SetValue(entity, newValue);
            }

            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteByScoUserIdAsync(string scoUserId)
        {
            var report = await _context.UploadReports
                .FirstOrDefaultAsync(x => x.ScoUserId == scoUserId);

            if (report == null)
                return false;

            var clientdetails = await _context.ClientDetails
               .Where(x => x.UploadReportId == report.Id)
               .ToListAsync();

            _context.ClientDetails.RemoveRange(clientdetails);
            _context.UploadReports.Remove(report);
            await _context.SaveChangesAsync();
            return true;
        }



        #region private methods 

        private async Task<UploadReport> UpdateExistingReportAsync(UploadReport existingReport, List<ClientDetail> clientRecords)
        {
            _context.Database.SetCommandTimeout(120);

            await DeleteDerivedTablesAsync(existingReport.Id);
            await _context.ClientDetails
                .Where(cd => cd.UploadReportId == existingReport.Id)
                .ExecuteDeleteAsync();

            foreach (var rec in clientRecords)
                rec.UploadReportId = existingReport.Id;

            await _context.AddRangeAsync(clientRecords);
            await _context.SaveChangesAsync();

            await AddRelatedEntitiesAsync(clientRecords, existingReport.Id);

            _context.Database.SetCommandTimeout(null);
            return existingReport;
        }
        private async Task<UploadReport> InsertNewReportAsync(string fileName, List<ClientDetail> clientRecords, string scoUserId, DateTime reportDate)
        {
            var newReport = new UploadReport
            {
                ScoUserId = scoUserId,
                ReportDate = reportDate,
                FileName = fileName
            };

            _context.UploadReports.Add(newReport);
            await _context.SaveChangesAsync();

            foreach (var rec in clientRecords)
                rec.UploadReportId = newReport.Id;

            await _context.AddRangeAsync(clientRecords);
            await _context.SaveChangesAsync();

            await AddRelatedEntitiesAsync(clientRecords, newReport.Id);

            return newReport;
        }


        private async Task AddRelatedEntitiesAsync(IEnumerable<ClientDetail> clientDetails, int reportId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            var connection = _context.Database.GetDbConnection();
            var sqlTransaction = transaction.GetDbTransaction(); // This is the missing link
            try
            {

                await using var command = connection.CreateCommand();

                command.Transaction = sqlTransaction;
                var customerDict = new Dictionary<string, Customer>();
                var productDict = new Dictionary<string, Product>();
                var orderDict = new Dictionary<string, CustomerOrder>();
                var orderitemDict = new Dictionary<string, OrderItem>();

                var subscriptionDict = new Dictionary<string, Subscription>();
                var contractBillToDict = new Dictionary<string, ContractBillTo>();
                var shipToDict = new Dictionary<string, ProductShipTo>();
                var productbilltoToDict = new Dictionary<string, ProductBillTo>();

                var financialDict = new Dictionary<string, FinancialDistributorBillTo>();
                var warrantyDict = new HashSet<string>();

                foreach (var cd in clientDetails)
                {
                    Customer? customer = null;
                    Product? product = null;
                    CustomerOrder? order = null;

                    if (!string.IsNullOrWhiteSpace(cd.EndCustomerId))
                    {
                        if (!customerDict.TryGetValue(cd.EndCustomerId, out customer))
                        {
                            command.CommandText = "usp_InsertCustomer";
                            command.CommandType = CommandType.StoredProcedure;

                            command.Parameters.Add(new SqlParameter("@EndCustomerId", cd.EndCustomerId ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerName", cd.EndCustomerName ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerGu", cd.EndCustomerGu ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerGuName", cd.EndCustomerGuName ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerAddress", cd.EndCustomerAddress ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerCity", cd.EndCustomerCity ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerState", cd.EndCustomerState ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerProvince", cd.EndCustomerProvince ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerCounty", cd.EndCustomerCounty ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerCountryRegion", cd.EndCustomerCountryRegion ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EndCustomerZipPostalCode", cd.EndCustomerZipPostalCode ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@UploadReportId", reportId));

                            if (connection.State != ConnectionState.Open)
                                await connection.OpenAsync();

                            await command.ExecuteNonQueryAsync();
                            customer = new Customer
                            {
                                EndCustomerId = cd.EndCustomerId
                            };

                            customerDict.Add(cd.EndCustomerId, customer);
                        }
                        command.Parameters.Clear();
                    }

                    if (!string.IsNullOrWhiteSpace(cd.InstanceNumber))
                    {
                        if (!productDict.TryGetValue(cd.InstanceNumber, out product))
                        {

                            command.CommandText = "usp_InsertProduct";
                            command.CommandType = CommandType.StoredProcedure;

                            command.Parameters.Add(new SqlParameter("@ProductOfferName", cd.ProductOfferName ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@Description", cd.Description ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ServiceSku", cd.ServiceSku ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@MajorMinor", cd.MajorMinor ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@InstanceNumber", cd.InstanceNumber ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ParentInstanceNumber", cd.ParentInstanceNumber ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@PakSerialNumber", cd.PakSerialNumber ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ParentPakSerialNumber", cd.ParentPakSerialNumber ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ProductFamily", cd.ProductFamily ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ProductGroup", cd.ProductGroup ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ProductSubType", cd.ProductSubType ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@Quantity", cd.Quantity ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@TotalNetPrice", cd.TotalNetPrice ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@MonthlyCost", cd.MonthlyCost ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@Currency", cd.Currency ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ServiceLevelOfferType", cd.ServiceLevelOfferType ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@LastDateOfSupport", cd.LastDateOfSupport ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@LastDateOfSale", cd.LastDateOfSale ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ShipDate", cd.ShipDate ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@SiteUrl", cd.SiteUrl ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ConsumptionHealth", cd.ConsumptionHealth ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@NextTrueForward", cd.NextTrueForward ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@EligibleForQuoting", cd.EligibleForQuoting ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@ReasonForIneligibility", cd.ReasonForIneligibility ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@CustomerSuccessManager", cd.CustomerSuccessManager ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@CustomerSuccessManagerEmail", cd.CustomerSuccessManagerEmail ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@PartnerSuccessManager", cd.PartnerSuccessManager ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@PartnerSuccessManagerEmail", cd.PartnerSuccessManagerEmail ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@SalesOwner", cd.SalesOwner ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@SalesOwnerEmail", cd.SalesOwnerEmail ?? (object)DBNull.Value));
                            command.Parameters.Add(new SqlParameter("@UploadReportId", reportId));

                            if (connection.State != ConnectionState.Open)
                                await connection.OpenAsync();

                            await command.ExecuteNonQueryAsync();

                            var productIdParam = new SqlParameter("@NewProductId", SqlDbType.Int)
                            {
                                Direction = ParameterDirection.Output
                            };
                            product = new Product
                            {
                                InstanceNumber = cd.InstanceNumber
                            };

                            productDict.Add(cd.InstanceNumber, product);
                        }
                        command.Parameters.Clear();
                    }

                    if (!string.IsNullOrWhiteSpace(cd.SoNumber))
                    {

                        if (!orderDict.TryGetValue(cd.SoNumber, out order))
                        {
                            order = new CustomerOrder
                            {
                                CustomerId = customer.EndCustomerId,
                                SoNumber = cd.SoNumber,
                                PoNumber = cd.PoNumber,
                                Currency = cd.Currency,
                                TotalAmount = cd.TotalNetPrice ?? 0,
                                Status = cd.Status,
                                WebOrderId = cd.WebOrderId,
                                CreatedDate = DateTime.UtcNow,
                                UploadReportId = reportId
                            };

                            orderDict[cd.SoNumber] = order;
                            await _context.CustomerOrders.AddAsync(order);
                        }





                        var orderItem = new OrderItem
                        {
                            OrderId = order.OrderId,
                            ProductId = TryParseInt(product.InstanceNumber) ?? 0,
                            Quantity = cd.Quantity,
                            UnitPrice = cd.MonthlyCost ?? 0,
                            TotalPrice = cd.TotalNetPrice ?? 0,
                            Order = order,
                            Product = product,
                            UploadReportId = reportId


                        };

                        await _context.OrderItems.AddAsync(orderItem);

                    }

                        if (!string.IsNullOrWhiteSpace(cd.SubscriptionIdContractNumber))
                        {

                            Subscription subscription = new Subscription
                            {
                                SubscriptionIdContractNumber = cd.SubscriptionIdContractNumber,
                                EndCustomerId = cd.EndCustomerId,
                                StartDate = cd.StartDate,
                                EndDate = cd.EndDate,
                                Status = cd.Status,
                                AutoRenewalTerm = cd.AutoRenewalTerm,
                                BillingFrequency = cd.BillingFrequency,
                                RenewalDate = cd.RenewalDate,
                                Product = product,
                                UploadReportId = reportId

                            };

                            subscriptionDict[cd.SubscriptionIdContractNumber] = subscription;
                            await _context.Subscriptions.AddAsync(subscription);

                        }

                        if (!string.IsNullOrWhiteSpace(cd.ContractBillToId))
                        {
                            if (!contractBillToDict.TryGetValue(cd.ContractBillToId, out var contractBillTo))
                            {
                                contractBillTo = new ContractBillTo
                                {
                                    ContractBillToId = cd.ContractBillToId,
                                    OrderId = order?.OrderId,
                                    ContractBillToName = cd.ContractBillToName,
                                    ContractBillToAddress = cd.ContractBillToAddress,
                                    ContractBillToCity = cd.ContractBillToCity,
                                    ContractBillToState = cd.ContractBillToState,
                                    ContractBillToProvince = cd.ContractBillToProvince,
                                    ContractBillToCountryRegion = cd.ContractBillToCountryRegion,
                                    ContractBillToZipPostalCode = cd.ContractBillToZipPostalCode,
                                    ContractBillToGuId = cd.ContractBillToGuId,
                                    ContractBillToGuName = cd.ContractBillToGuName,
                                    Order = order,
                                    UploadReportId = reportId

                                };
                                contractBillToDict[cd.ContractBillToId] = contractBillTo;

                                await _context.ContractBillTos.AddAsync(contractBillTo);
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(cd.ProductShipToId))
                        {
                            if (!shipToDict.TryGetValue(cd.ProductShipToId, out var shipTo))
                            {
                                shipTo = new ProductShipTo
                                {
                                    ProductShipToId = cd.ProductShipToId,
                                    OrderId = order?.OrderId,
                                    ProductShipToName = cd.ProductShipToName,
                                    ProductShipToAddress = cd.ProductShipToAddress,
                                    ProductShipToCity = cd.ProductShipToCity,
                                    ProductShipToState = cd.ProductShipToState,
                                    ProductShipToProvince = cd.ProductShipToProvince,
                                    ProductShipToCounty = cd.ProductShipToCounty,
                                    ProductShipToCountryRegion = cd.ProductShipToCountryRegion,
                                    ProductShipToPostalCode = cd.ProductShipToPostalCode,
                                    Order = order,
                                    UploadReportId = reportId

                                };
                                shipToDict[cd.ProductShipToId] = shipTo;

                                await _context.ProductShipTos.AddAsync(shipTo);
                            }
                        }
                        if (!string.IsNullOrWhiteSpace(cd.ProductBillToId))
                        {
                            if (!productbilltoToDict.TryGetValue(cd.ProductBillToId, out var productBillTo))
                            {
                                productBillTo = new ProductBillTo()
                                {
                                    ProductBillToId = cd.ProductBillToId,
                                    OrderId = order?.OrderId,
                                    ProductBillToName = cd.ProductBillToName,
                                    ProductBillToAddress = cd.ProductBillToAddress,
                                    ProductBillToCity = cd.ProductBillToCity,
                                    ProductBillToState = cd.ProductBillToState,
                                    ProductBillToProvince = cd.ProductBillToProvince,
                                    ProductBillToCountryRegion = cd.ProductBillToCountryRegion,
                                    ProductBillToPostalCode = cd.ProductBillToPostalCode,
                                    ProductBillToCounty = cd.ProductBillToCounty,
                                    Order = order,
                                    UploadReportId = reportId

                                };

                                productbilltoToDict[cd.ProductBillToId] = productBillTo;

                                await _context.ProductBillTos.AddAsync(productBillTo);
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(cd.FinancialDistributorBillToId))
                        {
                            if (!financialDict.TryGetValue(cd.FinancialDistributorBillToId, out var financial))
                            {
                                financial = new FinancialDistributorBillTo
                                {
                                    FinancialDistributorBillToId = cd.FinancialDistributorBillToId,
                                    OrderId = order?.OrderId,
                                    FinancialDistributorBillToName = cd.FinancialDistributorBillToName,
                                    FinancialDistributorBillToAddress = cd.FinancialDistributorBillToAddress,
                                    FinancialDistributorBillToCity = cd.FinancialDistributorBillToCity,
                                    FinancialDistributorBillToState = cd.FinancialDistributorBillToState,
                                    FinancialDistributorBillToProvince = cd.FinancialDistributorBillToProvince,
                                    FinancialDistributorBillToCountryRegion = cd.FinancialDistributorBillToCountryRegion,
                                    FinancialDistributorBillToZipPostalCode = cd.FinancialDistributorBillToZipPostalCode,
                                    FinancialDistributorBillToGuId = cd.FinancialDistributorBillToGuId,
                                    FinancialDistributorBillToGuName = cd.FinancialDistributorBillToGuName,
                                    Order = order,
                                    UploadReportId = reportId
                                };
                                financialDict[cd.FinancialDistributorBillToId] = financial;


                                await _context.FinancialDistributorBillTos.AddAsync(financial);
                            }
                        }

                        if (order != null && !string.IsNullOrWhiteSpace(cd.WarrantyType))
                        {
                            var warrantyKey = cd.SoNumber + "_" + cd.WarrantyType;


                            var warranty = new Warranty
                            {
                                WarrantyType = cd.WarrantyType,
                                WarrantyStatus = cd.WarrantyStatus,
                                WarrantyEndDate = cd.WarrantyEndDate,
                                Order = order,
                                UploadReportId = reportId

                            };

                            warrantyDict.Add(warrantyKey);
                            await _context.Warranties.AddAsync(warranty);

                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Failed to save client details and related entities.", ex);
            }
        }

        private async Task<(List<ClientDetail>, string, DateTime)> ReadExcelFileAsync(IFormFile file, string scoUserId)
        {
            var freshRecords = new List<ClientDetail>();
            string effectiveScoUserId = scoUserId;
            DateTime reportDateParsed = DateTime.UtcNow;

            using var stream = file.OpenReadStream();
            using var package = new ExcelPackage(stream);

            var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                ?? throw new Exception("No worksheet found.");

            if (worksheet.Dimension == null)
                throw new Exception("Worksheet is empty.");

            // Read CCO USER ID
            var scoUserFromSheet = GetTextRightOfLabel(worksheet, "CCO USER ID");
            if (!string.IsNullOrWhiteSpace(scoUserFromSheet))
                effectiveScoUserId = scoUserFromSheet.Trim();

            // Read Date
            object? rawDate = GetRawRightOfLabel(worksheet, "Date");
            string? textDate = GetTextRightOfLabel(worksheet, "Date");

            if (rawDate is double oa)
                reportDateParsed = DateTime.FromOADate(oa);
            else if (DateTime.TryParse(textDate, out var parsed))
                reportDateParsed = parsed;

            int endRow = worksheet.Dimension.End.Row;
            int endCol = worksheet.Dimension.End.Column;

            int headerRow = FindHeaderRow(worksheet, endRow);
            if (headerRow == -1)
                throw new Exception("Header row not found.");

            // Build property dictionary (normalized)
            var propByNormalized = typeof(ClientDetail)
                .GetProperties()
                .ToDictionary(p => Normalize(p.Name), p => p);

            // Map column index -> property
            var columnToProperty = new Dictionary<int, PropertyInfo>();

            for (int col = 1; col <= endCol; col++)
            {
                string headerText = worksheet.Cells[headerRow, col].Text?.Trim() ?? "";
                string normalizedHeader = Normalize(headerText);

                if (propByNormalized.TryGetValue(normalizedHeader, out var prop))
                {
                    columnToProperty[col] = prop;
                }
            }

            // Read data rows
            for (int row = headerRow + 1; row <= endRow; row++)
            {
                var record = new ClientDetail();
                bool populated = false;

                foreach (var kv in columnToProperty)
                {
                    int col = kv.Key;
                    var prop = kv.Value;

                    var cell = worksheet.Cells[row, col];

                    string text = cell.Text?.Trim();
                    object raw = cell.Value;

                    object value = ConvertCellValue(prop.PropertyType, raw, text);

                    if (value != null)
                    {
                        prop.SetValue(record, value);
                        populated = true;
                    }
                }

                if (populated)
                    freshRecords.Add(record);
            }

            return (freshRecords, effectiveScoUserId, reportDateParsed);
        }
        private async Task<(List<ClientDetail>, string, DateTime)> ReadCsvFileAsync(IFormFile file, string scoUserId)
        {
            var freshRecords = new List<ClientDetail>();
            string effectiveScoUserId = scoUserId;
            DateTime reportDateParsed = DateTime.UtcNow;


            // BOM-aware reader
            using var reader = new StreamReader(
                file.OpenReadStream(),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                detectEncodingFromByteOrderMarks: true);

            // Use CsvHelper to reliably parse commas inside quotes
            var config = new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,      // we'll find the real header ourselves
                Delimiter = ",",
                DetectColumnCountChanges = false,
                BadDataFound = null,
                MissingFieldFound = null,
                HeaderValidated = null,
            };

            using var csv = new CsvReader(reader, config);

            string[]? headerRow = null;

            Dictionary<int, PropertyInfo> columnToProperty = new();

            var propByNormalized = typeof(ClientDetail)
                .GetProperties()
                .ToDictionary(p => Normalize(p.Name), p => p);

            while (csv.Read())
            {
                var row = csv.Parser.Record ?? Array.Empty<string>();
                if (row.Length == 0) continue;
                // var ssid = Normalize(row[0]);

                if (LabelEquals(row[0], "CCO USER ID"))
                {
                    effectiveScoUserId = row[1]?.Trim();
                    continue;
                }
                if (LabelEquals(row[0], "Date"))
                {
                    var dateString = row[1]?.Trim();
                    if (!string.IsNullOrEmpty(dateString) && DateTime.TryParse(dateString, out var parsedDate))
                    {
                    var dateText =  currentRow[1]?.Trim() : null;
                    if (!string.IsNullOrEmpty(dateText) && DateTime.TryParse(dateText, out var parsedDate))
                    {
                        reportDateParsed = DateTime.UtcNow;
                    }
                    continue;
                }

                var norm = row.Select(Normalize).ToArray();

                bool looksLikeHeader =
                    norm.Contains("productoffername") &&
                    norm.Contains("subscriptionidcontractnumber") &&
                    norm.Contains("status");

                if (looksLikeHeader)
                {
                    headerRow = row;
                    break;
                }
            }

            if (headerRow == null)
                throw new InvalidDataException("Could not find the table header row in the CSV.");

            for (int i = 0; i < headerRow.Length; i++)
            {
                var h = headerRow[i] ?? string.Empty;
                var normalized = Normalize(h);
                if (propByNormalized.TryGetValue(normalized, out var prop))
                {
                    columnToProperty[i] = prop;
                }
            }

            // 3) Read data rows
            while (csv.Read())
            {
                var row = csv.Parser.Record ?? Array.Empty<string>();
                if (row.Length == 0) continue;

                var record = new ClientDetail();
                bool populated = false;

                foreach (var kv in columnToProperty)
                {

                    int colIndex = kv.Key;
                    var prop = kv.Value;

                    string text = colIndex < row.Length ? row[colIndex]?.Trim() : null;

                    object value = ConvertCellValue(prop.PropertyType, rawValue: null, text: text);

                    if (value != null)
                    {
                        prop.SetValue(record, value);
                        populated = true;
                    }
                }



                if (populated)
                    freshRecords.Add(record);
            }

            if (string.IsNullOrWhiteSpace(effectiveScoUserId))
                effectiveScoUserId = scoUserId;

            reportDateParsed = DateTime.UtcNow;



            return (freshRecords, effectiveScoUserId, reportDateParsed);
        }
        private async Task DeleteDerivedTablesAsync(int reportId)
        {
            await _context.OrderItems.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.Warranties.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.ProductBillTos.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.FinancialDistributorBillTos.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.ProductShipTos.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.ContractBillTos.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.Subscriptions.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.CustomerOrders.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.Customers.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
            await _context.Products.Where(x => x.UploadReportId == reportId).ExecuteDeleteAsync();
        }

        private static int? TryParseInt(string? s)
        {
            if (int.TryParse(s, out var i)) return i;
            return null;
        }

        private static int TryParseGuidToInt(string? s)
        {
            // best-effort conversion; replace with proper mapping for your schema
            if (int.TryParse(s, out var i)) return i;
            return 0;
        }

        private int FindHeaderRow(ExcelWorksheet ws, int maxRow)
        {
            var expectedHeaders = new[]
            {
                "Product", "Description", "Subscription", "Status", "Start Date", "End Date", "Renewal"
            };

            for (int row = 1; row <= maxRow; row++)
            {
                int matches = 0;
                for (int col = 1; col <= ws.Dimension.End.Column; col++)
                {
                    var text = ws.Cells[row, col].Text?.Trim();
                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    if (expectedHeaders.Any(e => text.Contains(e, StringComparison.OrdinalIgnoreCase)))
                        matches++;
                }

                if (matches >= 3)
                    return row;
            }

            return -1;
        }


        private string Normalize(string header)
        {
            if (header == null) return string.Empty;
            return string.Concat(header
                .Where(char.IsLetterOrDigit))
                .ToLower();
        }

        private object ConvertCellValue(Type targetType, object rawValue, string text)
        {
            Type t = Nullable.GetUnderlyingType(targetType) ?? targetType;

            // If both empty
            if (rawValue == null && string.IsNullOrWhiteSpace(text))
                return null;

            // STRING FIX (very important)
            if (t == typeof(string))
            {
                if (rawValue != null)
                    return rawValue.ToString().Trim();

                return text?.Trim();
            }

            // NUMBER TYPES
            if (t == typeof(int) || t == typeof(decimal) ||
                t == typeof(double) || t == typeof(long))
            {
                if (rawValue != null)
                {
                    try
                    {
                        return Convert.ChangeType(rawValue, t);
                    }
                    catch { }
                }

                if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var num))
                    return Convert.ChangeType(num, t);

                return null;
            }

            // DATETIME
            if (t == typeof(DateTime))
            {
                if (rawValue is double d)
                    return DateTime.FromOADate(d);

                if (DateTime.TryParse(text, out var dt))
                    return dt;

                return null;
            }

            // BOOL
            if (t == typeof(bool))
            {
                if (bool.TryParse(text, out var b))
                    return b;

                return text == "1" || text?.ToLower() == "yes";
            }

            return rawValue ?? text;
        }
        private string? GetTextRightOfLabel(ExcelWorksheet ws, string label, int maxRows = 20, int maxCols = 5)
        {
            for (int row = 1; row <= Math.Min(ws.Dimension.End.Row, maxRows); row++)
            {
                for (int col = 1; col <= Math.Min(ws.Dimension.End.Column, maxCols); col++)
                {
                    string text = ws.Cells[row, col].Text?.Trim();

                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    if (LabelEquals(text, label))
                    {
                        int rightCol = col + 1;
                        if (rightCol <= ws.Dimension.End.Column)
                            return ws.Cells[row, rightCol].Text?.Trim();
                    }
                }
            }
            return null;
        }

        private object? GetRawRightOfLabel(ExcelWorksheet ws, string label, int maxRows = 20, int maxCols = 5)
        {
            for (int row = 1; row <= Math.Min(ws.Dimension.End.Row, maxRows); row++)
            {
                for (int col = 1; col <= Math.Min(ws.Dimension.End.Column, maxCols); col++)
                {
                    string text = ws.Cells[row, col].Text?.Trim();

                    if (!LabelEquals(text, label))
                        continue;

                    int rightCol = col + 1;
                    if (rightCol <= ws.Dimension.End.Column)
                        return ws.Cells[row, rightCol].Value;
                }
            }
            return null;
        }

        private bool LabelEquals(string? cellText, string expected)
        {
            string NormalizeLocal(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(cellText)) return false;
            return NormalizeLocal(cellText) == NormalizeLocal(expected);
        }

        #endregion
    }


}