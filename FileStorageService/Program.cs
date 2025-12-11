using FileStorageService.Data;
using FileStorageService.Hashing;
using FileStorageService.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<StorageDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IFileRepository, PostgresFileRepository>();
builder.Services.AddSingleton<IFileHashCalculator, Sha256FileHashCalculator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<StorageDbContext>();
    dbContext.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();