using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AlterForm.Shared.Domain;

namespace AlterForm;

public class AlterDB : IdentityDbContext<AlterUser, IdentityRole<Guid>, Guid>, IDataProtectionKeyContext
{
    public AlterDB(DbContextOptions<AlterDB> options) : base(options) {}

    public DbSet<DataProtectionKey> DataProtectionKeys {get;set;} = null!;
    public DbSet<AlterSetting> settings {get;set;} 
    public DbSet<Tag> tags {get;set;}
    public DbSet<Artwork> artwork {get;set;}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }

}