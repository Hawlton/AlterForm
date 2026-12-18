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
    public DbSet<TagImplication> tag_implications {get;set;}

    protected override void OnModelCreating(ModelBuilder b)
{
    base.OnModelCreating(b);

    b.Entity<Tag>(t =>
    {
        t.HasIndex(x => x.name).IsUnique();
        t.HasOne(x => x.canonical).WithMany(x => x.aliases)
         .HasForeignKey(x => x.canonical_id).OnDelete(DeleteBehavior.Restrict);
    });

    b.Entity<TagImplication>(ti =>
    {
        ti.HasKey(x => new { x.antecedent_id, x.consequent_id }); // no duplicate rules
        ti.HasOne(x => x.antecedent).WithMany(t => t.implies).HasForeignKey(x => x.antecedent_id);
        ti.HasOne(x => x.consequent).WithMany(t => t.implied_by).HasForeignKey(x => x.consequent_id);
        ti.HasIndex(x => x.consequent_id);
        ti.ToTable(t => t.HasCheckConstraint("ck_tag_implication_no_self", "antecedent_id <> consequent_id"));
    });

    b.Entity<ContentTag>(ct =>
    {
        ct.HasKey(x => new { x.content_id, x.tag_id });
        ct.HasOne(x => x.content).WithMany(c => c.tags).HasForeignKey(x => x.content_id);
        ct.HasOne(x => x.tag).WithMany().HasForeignKey(x => x.tag_id);
        ct.HasIndex(x => x.tag_id); // this is the index your searches will use
    });
}

    

}