using ApiGateway.Clients;
using ApiGateway.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient<IFileStorageClient, FileStorageClient>(c => 
    c.BaseAddress = new Uri(builder.Configuration["Services:FileStorage"]!));

builder.Services.AddHttpClient<IFileAnalysisClient, FileAnalysisClient>(c => 
    c.BaseAddress = new Uri(builder.Configuration["Services:FileAnalysis"]!));

builder.Services.AddScoped<IWorksService, WorksService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();