using ClientReport.Entities;
using CsvHelper;
using CsvHelper.Configuration;
using HotChocolate.Language;
using HotChocolate.Resolvers;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Configuration;
using System.Formats.Asn1;
using System.Globalization;
using System.Reflection;
using System.Text;



namespace ClientReport
{
    public class ClientReportService : IClientReportService
    {
        private readonly AppDbContext _context;

        public ClientReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UploadReports> UploadReportAsync(IFormFile file, string scoUserId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file.");

            var freshRecords = new List<ClientDetails>();
            string effectiveScoUserId = scoUserId;
            DateTime reportDateParsed = DateTime.UtcNow;

            var extension = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension == ".xlsx")
            {
                using var stream = file.OpenReadStream();
                using var package = new ExcelPackage(stream);

                var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                    ?? throw new Exception("No worksheet found.");

                if (worksheet.Dimension == null)
                    throw new Exception("Worksheet is empty.");

                string? scoUserIdFromSheet = GetTextRightOfLabel(worksheet, "CCO USER ID");
                effectiveScoUserId = string.IsNullOrWhiteSpace(scoUserIdFromSheet)
                   ? scoUserId
                   : scoUserIdFromSheet;

                reportDateParsed = DateTime.UtcNow;
                {
                    object? dateRaw = GetRawRightOfLabel(worksheet, "Date");
                    string? dateText = GetTextRightOfLabel(worksheet, "Date");
                    if (dateRaw is double oa) reportDateParsed = DateTime.FromOADate(oa);
                    else if (DateTime.TryParse(dateText, out var parsed)) reportDateParsed = parsed;
                }

                int endRow = worksheet.Dimension.End.Row;
                int endCol = worksheet.Dimension.End.Column;
                int headerRow = FindHeaderRow(worksheet, endRow);
                if (headerRow == -1)
                    throw new Exception("Unable to find header row.");

                var headers = new Dictionary<int, string>();
                for (int col = 1; col <= endCol; col++)
                {
                    var text = worksheet.Cells[headerRow, col].Text?.Trim();
                    if (!string.IsNullOrWhiteSpace(text)) headers[col] = text;
                }
                //to store the normalized data and the actual value
                var props = typeof(ClientDetails)
                    .GetProperties()
                    .ToDictionary(p => Normalize(p.Name), p => p);

                for (int row = headerRow + 1; row <= endRow; row++)
                {
                    var record = new ClientDetails();
                    bool populated = false;

                    foreach (var kv in headers)
                    {
                        int col = kv.Key;
                        string header = kv.Value;
                        string normalized = Normalize(header);

                        if (!props.TryGetValue(normalized, out PropertyInfo prop))
                            continue;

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

                    if (populated) freshRecords.Add(record);
                }
            }
            else if (extension == ".csv")
            {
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

                var propByNormalized = typeof(ClientDetails)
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

                // 2) Build a column → property map based on normalized names
                for (int i = 0; i < headerRow.Length; i++)
                {
                    var h = headerRow[i] ?? string.Empty;
                    var normalized = Normalize(h);
                    if (propByNormalized.TryGetValue(normalized, out var prop))
                    {
                        columnToProperty[i] = prop;
                    }
                }

                // 3) Read the data rows
                while (csv.Read())
                {
                    var row = csv.Parser.Record ?? Array.Empty<string>();
                    if (row.Length == 0) continue;

                    var record = new ClientDetails();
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
            }
            else
            {
                throw new NotSupportedException("Only .xlsx and .csv files are supported.");
            }

            var existing = await _context.UploadReports
        .SingleOrDefaultAsync(r => r.ScoUserId == effectiveScoUserId);

            if (existing == null)
            {
                var newParent = new UploadReports
                {
                    ScoUserId = effectiveScoUserId,
                    ReportDate = reportDateParsed,
                    FileName = file.FileName,   // <- use FileName instead of Name

                };
                _context.UploadReports.Add(newParent);
                await _context.SaveChangesAsync();

                foreach (var rec in freshRecords)
                    rec.UploadReportId = newParent.Id;
                await _context.AddRangeAsync(freshRecords);
                await _context.SaveChangesAsync();






                // Persist related entities based on the saved ClientDetails
                await PersistRelatedEntitiesAsync(freshRecords);

                return newParent;
            }
            else
            {
                _context.Database.SetCommandTimeout(120);

                await _context.ClientDetails
                    .Where(cd => cd.UploadReportId == existing.Id)
                    .ExecuteDeleteAsync();

                // Good practice: Reset it back to default (null) or 30
                _context.Database.SetCommandTimeout(null);


                foreach (var rec in freshRecords)
                    rec.UploadReportId = existing.Id;

                await _context.AddRangeAsync(freshRecords);
                await _context.SaveChangesAsync();

                await PersistRelatedEntitiesAsync(freshRecords);

                return existing;

            }


        }







        public async Task<List<ClientDetails>> GetByScoUserIdAsync(string scoUserId)
        {
            return await _context.ClientDetails
                  .Where(x => x.UploadReport.ScoUserId == scoUserId)
                  .ToListAsync();
        }

        public async Task<ClientDetails> UpdateAsync(int id, ClientDetails input, List<string> providedFields)
        {
            var entity = await _context.ClientDetails.FindAsync(id);

            if (entity == null)
                throw new Exception("Client not found");

            foreach (var field in providedFields)
            {
                var property = typeof(ClientDetails).GetProperty(field);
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

      
        //#region Mapping Helpers

        //private void MapProductData(Product p, ClientDetails cd)
        //{
        //    p.Description = cd.Description;
        //    p.MajorMinor = cd.MajorMinor;
        //    p.InstanceNumber = cd.InstanceNumber;
        //    p.ParentInstanceNumber = cd.ParentInstanceNumber;
        //    p.PakSerialNumber = cd.PakSerialNumber;
        //    p.ParentPakSerialNumber = cd.ParentPakSerialNumber;
        //    p.ProductFamily = cd.ProductFamily;
        //    p.ProductGroup = cd.ProductGroup;
        //    p.ProductSubType = cd.ProductSubType;
        //    p.Quantity = TryParseInt(cd.Quantity);
        //    p.TotalNetPrice = cd.TotalNetPrice;
        //    p.MonthlyCost = cd.MonthlyCost;
        //    p.Currency = cd.Currency;
        //    p.ServiceLevelOfferType = cd.ServiceLevelOfferType;
        //    p.LastDateOfSupport = cd.LastDateOfSupport;
        //    p.LastDateOfSale = cd.LastDateOfSale;
        //    p.ShipDate = cd.ShipDate;
        //    p.SiteUrl = cd.SiteUrl;
        //    p.ConsumptionHealth = cd.ConsumptionHealth;
        //    p.NextTrueForward = cd.NextTrueForward;
        //    p.EligibleForQuoting = cd.EligibleForQuoting;
        //    p.ReasonForIneligibility = cd.ReasonForIneligibility;
        //    p.CustomerSuccessManager = cd.CustomerSuccessManager;
        //    p.CustomerSuccessManagerEmail = cd.CustomerSuccessManagerEmail;
        //    p.PartnerSuccessManager = cd.PartnerSuccessManager;
        //    p.PartnerSuccessManagerEmail = cd.PartnerSuccessManagerEmail;
        //    p.SalesOwner = cd.SalesOwner;
        //    p.SalesOwnerEmail = cd.SalesOwnerEmail;
        //}

        //private void MapCustomerData(Customer c, ClientDetails cd)
        //{
        //    c.EndCustomerName = cd.EndCustomerName;
        //    c.EndCustomerGu = cd.EndCustomerGu;
        //    c.EndCustomerGuName = cd.EndCustomerGuName;
        //    c.EndCustomerAddress = cd.EndCustomerAddress;
        //    c.EndCustomerCity = cd.EndCustomerCity;
        //    c.EndCustomerState = cd.EndCustomerState;
        //    c.EndCustomerProvince = cd.EndCustomerProvince;
        //    c.EndCustomerCounty = cd.EndCustomerCounty;
        //    c.EndCustomerCountryRegion = cd.EndCustomerCountryRegion;
        //    c.EndCustomerZipPostalCode = cd.EndCustomerZipPostalCode;
        //}

        //private void MapContractBillToData(ContractBillTo cbt, ClientDetails cd)
        //{
        //    cbt.ContractBillToName = cd.ContractBillToName;
        //    cbt.ContractBillToAddress = cd.ContractBillToAddress;
        //    cbt.ContractBillToCity = cd.ContractBillToCity;
        //    cbt.ContractBillToState = cd.ContractBillToState;
        //    cbt.ContractBillToCountryRegion = cd.ContractBillToCountryRegion;
        //    cbt.ContractBillToZipPostalCode = cd.ContractBillToZipPostalCode;
        //}

        //private void MapShipToData(ProductShipTo pst, ClientDetails cd)
        //{
        //    pst.ProductShipToName = cd.ProductShipToName;
        //    pst.ProductShipToAddress = cd.ProductShipToAddress;
        //    pst.ProductShipToCity = cd.ProductShipToCity;
        //    pst.ProductShipToState = cd.ProductShipToState;
        //    pst.ProductShipToProvince = cd.ProductShipToProvince;
        //    pst.ProductShipToCounty = cd.ProductShipToCounty;
        //    pst.ProductShipToCountryRegion = cd.ProductShipToCountryRegion;
        //    pst.ProductShipToPostalCode = cd.ProductShipToPostalCode;
        //}

        //private void MapFinancialData(FinancialDistributorBillTo fdb, ClientDetails cd)
        //{
        //    fdb.FinancialDistributorBillToName = cd.FinancialDistributorBillToName;
        //    fdb.FinancialDistributorBillToAddress = cd.FinancialDistributorBillToAddress;
        //    fdb.FinancialDistributorBillToCity = cd.FinancialDistributorBillToCity;
        //    fdb.FinancialDistributorBillToState = cd.FinancialDistributorBillToState;
        //    fdb.FinancialDistributorBillToProvince = cd.FinancialDistributorBillToProvince;
        //    fdb.FinancialDistributorBillToCountryRegion = cd.FinancialDistributorBillToCountryRegion;
        //    fdb.FinancialDistributorBillToZipPostalCode = cd.FinancialDistributorBillToZipPostalCode;
        //    fdb.FinancialDistributorBillToGuId = cd.FinancialDistributorBillToGuId;
        //    fdb.FinancialDistributorBillToGuName = cd.FinancialDistributorBillToGuName;
        //}


        private async Task PersistRelatedEntitiesAsync(IEnumerable<ClientDetails> clientDetails)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                var products = new Product();
                var customers = new Customer();
                var orders = new CustomerOrder();
                var subscriptions = new Subscription();
                var contractBillTos = new ContractBillTo();
                var shipTos = new ProductShipTo();
                var financials = new FinancialDistributorBillTo();
                var warranties = new Warranty();
                var orderItems = new OrderItem();
                var customerDict = new Dictionary<string, Customer>();
                var subscriberDict = new Dictionary<string, Subscription>();
                var orderDict = new Dictionary<string, CustomerOrder>();



                foreach (var cd in clientDetails)
                {
                    // product

                    if (!string.IsNullOrWhiteSpace(cd.ProductOfferName) ||
                        !string.IsNullOrWhiteSpace(cd.ServiceSku))
                    {
                        Product existing = await _context.Product
                              .FirstOrDefaultAsync(p =>
                                  p.ProductOfferName == cd.ProductOfferName &&
                                  p.ServiceSku == cd.ServiceSku);


                        products = new Product
                        {
                            ProductOfferName = cd.ProductOfferName,
                            Description = cd.Description,
                            ServiceSku = cd.ServiceSku,
                            MajorMinor = cd.MajorMinor,
                            InstanceNumber = cd.InstanceNumber,
                            ParentInstanceNumber = cd.ParentInstanceNumber,
                            PakSerialNumber = cd.PakSerialNumber,
                            ParentPakSerialNumber = cd.ParentPakSerialNumber,
                            ProductFamily = cd.ProductFamily,
                            ProductGroup = cd.ProductGroup,
                            ProductSubType = cd.ProductSubType,
                            Quantity = TryParseInt(cd.Quantity),
                            TotalNetPrice = cd.TotalNetPrice,
                            MonthlyCost = cd.MonthlyCost,
                            Currency = cd.Currency,
                            ServiceLevelOfferType = cd.ServiceLevelOfferType,
                            LastDateOfSupport = cd.LastDateOfSupport,
                            LastDateOfSale = cd.LastDateOfSale,
                            ShipDate = cd.ShipDate,
                            SiteUrl = cd.SiteUrl,
                            ConsumptionHealth = cd.ConsumptionHealth,
                            NextTrueForward = cd.NextTrueForward,
                            EligibleForQuoting = cd.EligibleForQuoting,
                            ReasonForIneligibility = cd.ReasonForIneligibility,
                            CustomerSuccessManager = cd.CustomerSuccessManager,
                            CustomerSuccessManagerEmail = cd.CustomerSuccessManagerEmail,
                            PartnerSuccessManager = cd.PartnerSuccessManager,
                            PartnerSuccessManagerEmail = cd.PartnerSuccessManagerEmail,
                            SalesOwner = cd.SalesOwner,
                            SalesOwnerEmail = cd.SalesOwnerEmail,
                        };
                        if (existing == null)
                        {
                            _context.Product.Add(products);
                            _context.SaveChanges(); // Save to get the ProductId for relationships


                        }
                        else
                        {
                            products.ProductId = existing.ProductId;
                            existing = products;
                            _context.Update(existing);
                            _context.SaveChanges();
                        }
                    }

                    // customer


                    if (!string.IsNullOrWhiteSpace(cd.EndCustomerId))
                    {
                        if (!customerDict.TryGetValue(cd.EndCustomerId, out var customer))
                        {
                            var existing = await _context.Customer
                                 .FirstOrDefaultAsync(x => x.EndCustomerId == cd.EndCustomerId);

                            if (existing == null)
                            {
                                customers = new Customer
                                {
                                    EndCustomerId = cd.EndCustomerId,
                                    EndCustomerName = cd.EndCustomerName,
                                    EndCustomerGu = cd.EndCustomerGu,
                                    EndCustomerGuName = cd.EndCustomerGuName,
                                    EndCustomerAddress = cd.EndCustomerAddress,
                                    EndCustomerCity = cd.EndCustomerCity,
                                    EndCustomerState = cd.EndCustomerState,
                                    EndCustomerProvince = cd.EndCustomerProvince,
                                    EndCustomerCounty = cd.EndCustomerCounty,
                                    EndCustomerCountryRegion = cd.EndCustomerCountryRegion,
                                    EndCustomerZipPostalCode = cd.EndCustomerZipPostalCode

                                };

                                _context.Customer.Add(customers);
                                _context.SaveChanges();



                                customerDict[cd.EndCustomerId] = customers;
                            }
                        }

                        // order
                        CustomerOrder? order = null;

                        if (!string.IsNullOrWhiteSpace(cd.SoNumber))
                        {

                            if (!orderDict.TryGetValue(cd.SoNumber, out var customerOrder))
                            {

                                var existing = await _context.CustomerOrder.AsNoTracking()
                                .FirstOrDefaultAsync(o => o.SoNumber == cd.SoNumber);

                                if (existing == null)
                                {
                                    orders = new CustomerOrder
                                    {
                                        CustomerId = customers.EndCustomerId,
                                        SoNumber = cd.SoNumber,
                                        PoNumber = cd.PoNumber,
                                        Currency = cd.Currency,
                                        TotalAmount = cd.TotalNetPrice ?? 0,
                                        OrderDate = DateTime.UtcNow,
                                        Status = cd.Status,
                                        WebOrderId = cd.WebOrderId,
                                        CreatedDate = DateTime.UtcNow,


                                    };

                                    _context.CustomerOrder.Add(orders);
                                    _context.SaveChanges();

                                    orderDict[cd.SoNumber] = orders;
                                }
                            }

                        }

                        // order item
                        if (products != null)
                        {
                            var orderItem = await _context.OrderItem
                                .FirstOrDefaultAsync(oi =>
                                    oi.OrderId == orders.OrderId &&
                                    oi.ProductId == products.ProductId);

                            if (orderItem == null)
                            {
                                orderItem = new OrderItem
                                {
                                    OrderId = orders.OrderId,
                                    ProductId = products.ProductId,
                                    Quantity = TryParseInt(cd.Quantity) ?? 1,
                                    UnitPrice = cd.MonthlyCost ?? 0,
                                    TotalPrice = cd.TotalNetPrice ?? 0,
                                    Order = orders,
                                    Product = products
                                };

                                await _context.OrderItem.AddAsync(orderItem);
                                _context.SaveChanges();
                            }
                        }

                        // subscription
                        Subscription? subscription = null;


                        if (!string.IsNullOrWhiteSpace(cd.SubscriptionIdContractNumber))
                        {
                            if (!subscriberDict.TryGetValue(cd.SubscriptionIdContractNumber, out var subscribe))
                            {

                                subscription = await _context.Subscription.AsNoTracking()
                                .FirstOrDefaultAsync(s =>
                                    s.SubscriptionIdContractNumber == cd.SubscriptionIdContractNumber);

                                if (subscription == null)
                                {
                                    subscription = new Subscription
                                    {
                                        SubscriptionIdContractNumber = cd.SubscriptionIdContractNumber,
                                        EndCustomerId = cd.EndCustomerId,
                                        StartDate = cd.StartDate,
                                        EndDate = cd.EndDate,
                                        Status = cd.Status,
                                        AutoRenewalTerm = cd.AutoRenewalTerm,
                                        BillingFrequency = cd.BillingFrequency,
                                        RenewalDate = cd.RenewalDate,
                                        Product = products,



                                    };

                                    await _context.Subscription.AddAsync(subscription);
                                    _context.SaveChanges();
                                }


                                subscriberDict[cd.SubscriptionIdContractNumber] = subscription;

                            }
                        }



                        // billto / shipto / financial distributor
                        if (order != null)
                        {
                            if (!string.IsNullOrWhiteSpace(cd.ContractBillToId))
                            {
                                var existing = await _context.ContractBillTo.FindAsync(cd.ContractBillToId);

                                if (existing == null)
                                {
                                    ContractBillTo contractBillTo = new ContractBillTo
                                    {
                                        ContractBillToId = cd.ContractBillToId,
                                        OrderId = orders.OrderId,
                                        ContractBillToName = cd.ContractBillToName,
                                        ContractBillToAddress = cd.ContractBillToAddress,
                                        ContractBillToCity = cd.ContractBillToCity,
                                        ContractBillToState = cd.ContractBillToState,
                                        ContractBillToProvince = cd.ContractBillToProvince,
                                        ContractBillToCountryRegion = cd.ContractBillToCountryRegion,
                                        ContractBillToZipPostalCode = cd.ContractBillToZipPostalCode,
                                        ContractBillToGuId = cd.ContractBillToGuId,
                                        ContractBillToGuName = cd.ContractBillToGuName,
                                        Order = orders

                                    };

                                    await _context.ContractBillTo.AddAsync(contractBillTo);
                                    _context.SaveChanges();
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(cd.ProductShipToId))
                            {
                                var existing = await _context.ProductShipTo.FindAsync(cd.ProductShipToId);

                                if (existing == null)
                                {
                                    ProductShipTo productShipTo = new ProductShipTo
                                    {
                                        ProductShipToId = cd.ProductShipToId,
                                        OrderId = orders.OrderId,
                                        ProductShipToName = cd.ProductShipToName,
                                        ProductShipToAddress = cd.ProductShipToAddress,
                                        ProductShipToCity = cd.ProductShipToCity,
                                        ProductShipToState = cd.ProductShipToState,
                                        ProductShipToProvince = cd.ProductShipToProvince,
                                        ProductShipToCounty = cd.ProductShipToCounty,
                                        ProductShipToCountryRegion = cd.ProductShipToCountryRegion,
                                        ProductShipToPostalCode = cd.ProductShipToPostalCode,
                                        Order = orders

                                    };

                                    await _context.ProductShipTo.AddAsync(productShipTo);
                                    _context.SaveChanges();
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(cd.FinancialDistributorBillToId))
                            {
                                var existing = await _context.FinancialDistributorBillTo
                                    .FindAsync(cd.FinancialDistributorBillToId);

                                if (existing == null)
                                {
                                    FinancialDistributorBillTo financialDistributorBillTo = new FinancialDistributorBillTo
                                    {
                                        FinancialDistributorBillToId = cd.FinancialDistributorBillToId,
                                        OrderId = orders.OrderId,
                                        FinancialDistributorBillToName = cd.FinancialDistributorBillToName,
                                        FinancialDistributorBillToAddress = cd.FinancialDistributorBillToAddress,
                                        FinancialDistributorBillToCity = cd.FinancialDistributorBillToCity,
                                        FinancialDistributorBillToState = cd.FinancialDistributorBillToState,
                                        FinancialDistributorBillToProvince = cd.FinancialDistributorBillToProvince,
                                        FinancialDistributorBillToCountryRegion = cd.FinancialDistributorBillToCountryRegion,
                                        FinancialDistributorBillToZipPostalCode = cd.FinancialDistributorBillToZipPostalCode,
                                        FinancialDistributorBillToGuId = cd.FinancialDistributorBillToGuId,
                                        FinancialDistributorBillToGuName = cd.FinancialDistributorBillToGuName,
                                        Order = orders

                                    };

                                    await _context.FinancialDistributorBillTo.AddAsync(financialDistributorBillTo);
                                    _context.SaveChanges();
                                }
                            }
                        }

                        // warranty
                        if (
                            (!string.IsNullOrWhiteSpace(cd.WarrantyType) ||
                             cd.WarrantyEndDate != null))
                        {
                            var existingWarranty = await _context.Warranty
                                .FirstOrDefaultAsync(w =>
                                    w.OrderId == orders.OrderId &&
                                    w.WarrantyType == cd.WarrantyType);

                            if (existingWarranty == null)
                            {
                                Warranty warranty = new Warranty
                                {
                                    OrderId = orders.OrderId,
                                    WarrantyType = cd.WarrantyType,
                                    WarrantyStatus = cd.WarrantyStatus,
                                    WarrantyEndDate = cd.WarrantyEndDate,
                                    Order = order
                                };

                                await _context.Warranty.AddAsync(warranty);
                                _context.SaveChanges();
                            }
                        }
                    }


                }
                await _context.SaveChangesAsync();
                // Commit the transaction
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {

                // Log the exception
                throw new Exception("Failed to save client details and related entities.", ex);
            }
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
            if (string.IsNullOrWhiteSpace(text) && rawValue == null)
                return null;

            Type t = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (t == typeof(string))
                return text;

            if (t == typeof(int))
            {
                // First try parsing from text
                if (int.TryParse(text, out var i)) return i;

                // Then try rawValue if it's numeric
                if (rawValue is double d) return (int)d;
                if (rawValue is int di) return di;

                return null;
            }

            if (t == typeof(decimal))
                return decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : null;

            if (t == typeof(DateTime))
            {
                if (rawValue is double oa)
                    return DateTime.FromOADate(oa);

                if (DateTime.TryParse(text, out var dt))
                    return dt;

                return null;
            }

            return text;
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


    }


}