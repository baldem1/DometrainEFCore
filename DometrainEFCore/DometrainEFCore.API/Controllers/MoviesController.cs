using DometrainEFCore.API.Data;
using DometrainEFCore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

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

    [HttpGet("{Id:guid}")]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] Guid Id)
    {
        var movie = await _context.Movies.FindAsync(Id);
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
    public async Task<IActionResult> Create([FromBody] Movie movie)
    {
        await _context.Movies.AddAsync(movie);
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPut]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] Guid Id, [FromBody] Movie movie)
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
    

[HttpDelete ("{Id:guid}")]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] Guid Id, Movie movie)
    {
        var existingMovie = await _context.Movies.FindAsync(Id);
        if (existingMovie is null)
            return NotFound();

        _context.Movies.Remove(existingMovie);
        await _context.SaveChangesAsync();
        return Ok();

    }
    
}   