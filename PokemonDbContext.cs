using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using PokemonImporter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonImporter
{

    public class PokemonDbContext : DbContext
    {

      //  private readonly string _connectionString;
        public PokemonDbContext() { }
        public PokemonDbContext(DbContextOptions options) : base(options) { }
        public DbSet<Pokemon> Pokemons { get; set; }

        // Standard constructor required for EF Core
        public PokemonDbContext(DbContextOptions<PokemonDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)  // properties for each attribute in Pokemon Table
        {
            // Configure properties here if needed, not in constructor parameters directly
            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Name);
            });

            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Type1);
            });
            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Type2);   // T2 null in some cases
            });
            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.HP);
            });

            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Attack);
            });
            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Defense);
            });
            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Sp_Atk);
            });

            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Sp_Def);
            });

            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Speed);
            });
            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Generation);
            });
            modelBuilder.Entity<Pokemon>(b =>
            {
                b.Property(p => p.Legendary);
            });

        }
    }
    public class PokemonDbContextFactory : IDesignTimeDbContextFactory<PokemonDbContext>
    {
        public PokemonDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PokemonDbContext>();
            var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=PokemonDb;Trusted_Connection=True;";    // FIX
            optionsBuilder.UseSqlServer(connectionString);

            return new PokemonDbContext(optionsBuilder.Options);
        }

    }
}

