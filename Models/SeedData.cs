using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace MotoApp_CassidyPerry.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new MotoAppContext(
                serviceProvider.GetRequiredService<DbContextOptions<MotoAppContext>>()))
            {
                // If DB has any Moto entries, stop.
                if (context.Moto.Any())
                {
                    return;
                }

                context.Moto.AddRange(
                   new Moto
                   {
                       Icon="🥸",
                       Name = "Mario",
                       Circuit = "Mario Circuit",
                       Team = "Red",
                       WorldRank = 1,
                       DriverNumber = 42
                   },
                   new Moto
                   {
                       Icon = "🐢", 
                       Name = "Luigi",
                       Circuit = "Luigi Circuit",
                       Team = "Blue",
                       WorldRank = 2,
                       DriverNumber = 17
                   },
                   new Moto
                   {
                       Icon = "👑",
                       Name = "Princess Peach",
                       Circuit = "Rainbow Road",
                       Team = "Red",
                       WorldRank = 3,
                       DriverNumber = 23
                   },
                   new Moto
                   {
                       Icon = "☠️",
                       Name = "Bowser",
                       Circuit = "Bowser's Castle",
                       Team = "Blue",
                       WorldRank = 4,
                       DriverNumber = 88
                   },
                   new Moto
                   {
                       Icon = "🦖",
                       Name = "Yoshi",
                       Circuit = "Yoshi's Island",
                       Team = "Red",
                       WorldRank = 5,
                       DriverNumber = 5
                   },
                   new Moto
                   {
                       Icon = "🍄",
                       Name = "Toad",
                       Circuit = "Toad's Turnpike",
                       Team = "Blue",
                       WorldRank = 6,
                       DriverNumber = 34
                   },
                   new Moto
                   {
                       Icon = "🐵",
                       Name = "Donkey Kong",
                       Circuit = "DK's Jungle Parkway",
                       Team = "Blue",
                       WorldRank = 7,
                       DriverNumber = 61
                   },
                   new Moto
                   {
                       Icon = "💰",
                       Name = "Wario",
                       Circuit = "Wario Stadium",
                       Team = "Red",
                       WorldRank = 8,
                       DriverNumber = 77
                   }
                );



                context.SaveChanges();
            }
        }
    }
}
