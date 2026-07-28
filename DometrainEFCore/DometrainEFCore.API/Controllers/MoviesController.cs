using DometrainEFCore.API.Data;
using DometrainEFCore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DometrainEFCore.API.Controllers;

[ApiController]
[Route("[controller]")]
public class MoviesController : Controller
{
    private readonly MoviesContext _context;

    public MoviesController(MoviesContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Movie>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var movies = await _context.Movies
            .AsNoTracking()
            .ToListAsync();
        return Ok(movies);
    }

    [HttpGet("{Identifier:int}")]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] int id)
    {
        //var movie = await _context.Movies.FindAsync(Identifier);
        var movie = await _context.Movies
            .Include(movie => movie.Genre)
            .SingleOrDefaultAsync(m => m.Identifier == id);
        
        return movie == null
            ? NotFound()
            : Ok(movie);
    }

    [HttpGet("by-year/{year:int}")]
    [ProducesResponseType(typeof(List<Movie>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllByYear([FromRoute] int year)
    {
      /*  var allMovies = _context.Movies;
        var filteredMovies = allMovies.Where(m => m.ReleaseDate.Year == year);
        return Ok(await filteredMovies.ToListAsync());
        */
     /*IQueryable<Movie> allMovies = _context.Movies;
      IQueryable<Movie> filteredMovies = allMovies.Where(m => m.ReleaseDate.Year == year);
      return Ok(await filteredMovies.ToListAsync());
      */
     
     /*var filteredMovies = from movie in _context.Movies
         where movie.ReleaseDate.Year == year
         select movie;
     return Ok(await filteredMovies.ToListAsync());
     */

     var filteredTitles = await _context.Movies
         .Where(movie => movie.ReleaseDate.Year == year)
         .Select(movie => new MovieTitle {Id = movie.Identifier, Title = movie.Title })
         .ToListAsync();
     return Ok(filteredTitles);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] List<Movie> movies)
    {
       await _context.Movies.AddRangeAsync(movies);
        await _context.SaveChangesAsync();

        return Ok(movies);
    /*
          var movieEntities = movies.Select(movie => new Movie
          {
              Identifier = movie.Identifier,
              Title = movie.Title,
              ReleaseDate = movie.ReleaseDate,
              Synopsis = movie.Synopsis,
              MainGenreId = movie.MainGenreId
          }).ToList();

          await _context.Movies.AddRangeAsync(movieEntities);
          await _context.SaveChangesAsync();

          return Ok(movieEntities);*/
      }
    
        [HttpPost("Genres")]
        public async Task<IActionResult> Create([FromBody] List<Genre> genres)
        {
            await _context.Genres.AddRangeAsync(genres);
            await _context.SaveChangesAsync();

            return Ok(genres);
        }
    

    [HttpPut]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int Id, [FromBody] Movie movie)
    {
        // throw new NotImplementedException();
        var existingMovie = await _context.Movies.FindAsync(Id);
            if (existingMovie is null)
                return NotFound();
            existingMovie.Title = movie.Title;
            existingMovie.ReleaseDate = movie.ReleaseDate;
            existingMovie.Synopsis = movie.Synopsis;
            await _context.SaveChangesAsync();
            return Ok(existingMovie);
    }
    

[HttpDelete ("{Id:int}")]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] int Id, Movie movie)
    {
        var existingMovie = await _context.Movies.FindAsync(Id);
        if (existingMovie is null)
            return NotFound();

        _context.Movies.Remove(existingMovie);
        await _context.SaveChangesAsync();
        return Ok();

    }
    
}   