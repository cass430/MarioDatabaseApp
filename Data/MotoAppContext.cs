using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MotoApp_CassidyPerry.Models;

    public class MotoAppContext : DbContext
    {
        public MotoAppContext (DbContextOptions<MotoAppContext> options)
            : base(options)
        {
        }

        public DbSet<MotoApp_CassidyPerry.Models.Moto> Moto { get; set; } = default!;
    }
