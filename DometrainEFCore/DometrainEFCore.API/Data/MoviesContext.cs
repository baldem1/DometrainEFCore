using DometrainEFCore.API.Data.EntityMapping;
using DometrainEFCore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DometrainEFCore.API.Data;

public class MoviesContext : DbContext
{
    public MoviesContext(DbContextOptions<MoviesContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>(); 
    public DbSet<Genre> Genres => Set<Genre>();
/*
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "");
        optionsBuilder.LogTo(Console.WriteLine);
        base.OnConfiguring(optionsBuilder);
    }
*/
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new MovieMapping());
    }
}