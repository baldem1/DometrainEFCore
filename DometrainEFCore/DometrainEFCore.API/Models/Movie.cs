namespace DometrainEFCore.API.Models;

public class Movie
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public string? Synopsis { get; set; }
}