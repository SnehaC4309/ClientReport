using AutoMapper;
using ClientReport.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ClientReport.Tests
{
    public class ClientReportServiceTests
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ClientReportService _service;

        public ClientReportServiceTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            _context = new AppDbContext(options);

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<ClientDetail, ClientReportDto>();
            });

            _mapper = mapperConfig.CreateMapper();

            _service = new ClientReportService(_context, _mapper);
        }

        private IFormFile CreateMockFile(string content, string fileName)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(content);
            writer.Flush();
            stream.Position = 0;

            return new FormFile(stream, 0, stream.Length, "file", fileName);
        }


        [Fact]
        public async Task UploadReportAsync_UnsupportedFile_ThrowsNotSupportedException()
        {
            var file = CreateMockFile("dummy content", "test.txt"); // .txt is unsupported

            await Assert.ThrowsAsync<NotSupportedException>(async () =>
                await _service.UploadReportAsync(file, "user1"));
        }
        [Fact]
        public async Task UploadReportAsync_ValidCsvFile_ReturnsResponse()
        {
            string csvContent = @"ProductOfferName,SubscriptionIdContractNumber,Status
                       ";
            var file = CreateMockFile(csvContent, "test.csv");

            var result = await _service.UploadReportAsync(file, "user1");

            Assert.NotNull(result);
            Assert.Equal("user1", result.ScoUserId);
            Assert.Single(result.clientDetailsDtos);
        }

        [Fact]
        public async Task UploadReportAsync_ValidExcelFile_ReturnsResponse()
        {
            //arrange
            using var stream = new MemoryStream();
            using (var package = new OfficeOpenXml.ExcelPackage(stream))
            {
                var ws = package.Workbook.Worksheets.Add("Sheet1");
                ws.Cells[1, 1].Value = "ProductOfferName";
                ws.Cells[1, 2].Value = "SubscriptionIdContractNumber";
                ws.Cells[1, 3].Value = "Status";



                package.Save();
            }

            stream.Position = 0;
            var file = new FormFile(stream, 0, stream.Length, "file", "test.xlsx");
            //act
            var result = await _service.UploadReportAsync(file, "user1");
            //assert
            Assert.NotNull(result);
            Assert.Equal("user1", result.ScoUserId);
            Assert.Single(result.clientDetailsDtos);
        }
    }
}
