using AutoMapper;
using ClientReport;
using ClientReport.Entities;
using HotChocolate.AspNetCore;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IClientReportService, ClientReportService>();
builder.Services.AddAutoMapper(typeof(MappingProfile));
//builder.Services
//    .AddGraphQLServer()
//    .AddQueryType<Query>()
//    .AddMutationType<Mutation>()
//    .AddProjections()
//    .AddFiltering()
//    .AddSorting()
//                                  // <-- required for file uploads
//    .ModifyRequestOptions(o => o.IncludeExceptionDetails = true)  // <— show full errors
//    .InitializeOnStartup()
//     .AddType<UploadType>();
ExcelPackage.License.SetNonCommercialPersonal("clientReport");


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();


app.Run();
