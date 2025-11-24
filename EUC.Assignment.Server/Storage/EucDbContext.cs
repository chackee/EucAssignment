using EUC.Assignment.Server.Storage.Entities;
using Microsoft.EntityFrameworkCore;

namespace EUC.Assignment.Server.Storage;

public class EucDbContext : DbContext
{
    public DbSet<ContactFormEntry> ContactFormEntries { get; set; }

    public EucDbContext(DbContextOptions<EucDbContext> options)
            : base(options)
    {
    }
}
