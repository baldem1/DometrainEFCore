using DometrainEFCore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DometrainEFCore.API.Data;

public class MoviesContext : DbContext
{
    public DbSet<Movie> Movies => Set<Movie>();
}