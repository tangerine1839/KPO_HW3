using FileAnalysisService.Clients;
using FileAnalysisService.Data;
using FileAnalysisService.Repositories;
using FileAnalysisService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AnalysisDbContext>(options =>
    options.UseNpgsql(connectionString));

var storageUrl = builder.Configuration["Services:FileStorageUrl"];
builder.Services.AddHttpClient<IFileStorageClient, FileStorageClient>(client =>
{
    client.BaseAddress = new Uri(storageUrl ?? "http://filestorage:8080");
});

builder.Services.AddScoped<IAnalysisReportRepository, PostgresReportRepository>();
builder.Services.AddScoped<IPlagiarismService, PlagiarismService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AnalysisDbContext>();
    dbContext.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();