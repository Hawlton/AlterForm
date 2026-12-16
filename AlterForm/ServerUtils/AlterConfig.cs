using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AlterForm;



public sealed class AlterConfig
{
    private readonly IDbContextFactory<AlterDB> db;
    public AlterSetting current_config = new();
    public AlterConfig(IDbContextFactory<AlterDB> _db) => db = _db;
    public bool alter_debug {get;set;} = true; // TODO: Change this to false after you build the site config page
    public async Task init_config()
    {
        Console.WriteLine("[//AlterForm//] Getting AF Site Settings...");
        using var context = await db.CreateDbContextAsync();
        var existing = await context.settings.OrderByDescending(e => e.updated_at).FirstOrDefaultAsync();
        if(existing != null)
        {
            Console.WriteLine($"[//AlterForm//] Config Found. Last Updated by: {existing.updated_by} at {existing.updated_at}");
            current_config = existing;
            return;
        }
        Console.WriteLine("[//AlterForm//] AF Site Settings cache empty. Populating.");
        context.settings.Add(current_config);
        await context.SaveChangesAsync();
        Console.WriteLine("[//AlterForm//] Site defaults saved. Update site settings from admin panel.");
    }

    public async Task update_config(AlterSetting new_config)
    {
        using var context = await db.CreateDbContextAsync();
        context.settings.Add(new_config);
        await context.SaveChangesAsync();
        current_config = new_config;
        Console.WriteLine($"[//AlterForm//] {new_config.updated_by} has updated AF Site Settings");
        Console.WriteLine($"[//AlterForm//] Current Time: {new_config.updated_at.ToString("G")}");
        Console.WriteLine($"[//AlterForm//] Reason: {new_config.update_reason}");
    }

}
