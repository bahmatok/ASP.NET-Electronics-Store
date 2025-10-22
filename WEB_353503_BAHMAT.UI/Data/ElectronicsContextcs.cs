using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WEB_353503_BAHMAT.Domain.Entities;

public class ElectronicsContext : DbContext
{
    public ElectronicsContext(DbContextOptions<ElectronicsContext> options)
        : base(options)
    {
    }

    public DbSet<WEB_353503_BAHMAT.Domain.Entities.Electronics> Electronics{ get; set; } = default!;
}