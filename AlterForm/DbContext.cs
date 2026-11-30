using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AlterForm;

namespace AlterForm;

public class AlterDB : IdentityDbContext<AlterUser, IdentityRole<Guid>, Guid>, IDataProtectionKeyContext
{
    public AlterDB(DbContextOptions<AlterDB> options) : base(options) {}

    public DbSet<DataProtectionKey> DataProtectionKeys {get;set;} = null!;
    public DbSet<AlterSetting> settings {get;set;} 

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AlterSetting>(e =>
        {
            e.ToTable("settings");
            e.HasKey(s => s.id);
            e.HasIndex(s => s.key).IsUnique();
            e.Property(s => s.key).HasMaxLength(128).IsRequired();
            e.Property(s => s.value).HasMaxLength(2048);
        });
    }

}