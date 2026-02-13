using ClientReport;
using HotChocolate.AspNetCore;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
//builder.Services.AddSwaggerGen();
//Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IClientReportService, ClientReportService>();


builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddProjections()
    .AddFiltering()
    .AddSorting()
                                  // <-- required for file uploads
    .ModifyRequestOptions(o => o.IncludeExceptionDetails = true)  // <— show full errors
    .InitializeOnStartup()
     .AddType<UploadType>();
 

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}



app.MapGraphQL("/graphql")
   .WithOptions(new GraphQLServerOptions
   {
       // ↓ allows uploads without the preflight header (DEV ONLY)
       EnforceMultipartRequestsPreflightHeader = false
   });

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

app.Run();
