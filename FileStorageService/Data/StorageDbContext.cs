using Microsoft.EntityFrameworkCore;

namespace FileStorageService.Data;

public class StorageDbContext : DbContext
{
    public StorageDbContext(DbContextOptions<StorageDbContext> options) : base(options) { }
    public DbSet<FileMetadataEntity> Files { get; set; } = null!;
}