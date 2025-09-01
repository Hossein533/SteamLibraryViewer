using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using SteamLibrary.Core.Models;

namespace SteamLibrary.DataAccess.Data
{
    public class SteamLibraryDbContext : DbContext
    {
        public SteamLibraryDbContext(DbContextOptions<SteamLibraryDbContext> options) : base(options)
        {

        }

        public DbSet<GameEntity> Games { get; set; }
        public DbSet<GameDetailsEntity> GameDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1:1 relationship Game <-> GameDetails
            modelBuilder.Entity<GameEntity>()
                .HasOne(g => g.Details)
                .WithOne(d => d.Game)
                .HasForeignKey<GameDetailsEntity>(d => d.AppId) // FK on GameDetails
                .IsRequired(false); // allow optional details if needed
        }
    }
}
