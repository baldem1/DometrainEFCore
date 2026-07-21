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
}