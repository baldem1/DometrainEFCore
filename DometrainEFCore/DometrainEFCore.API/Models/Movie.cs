

namespace DometrainEFCore.API.Models;

//[Table("Pictures")]
public class Movie
{
    // [Key]
    public int Identifier { get; set; }
    //Datannotation
  //  [MaxLength(128)]
  // [Column(TypeName = "varchar")]
    public string? Title { get; set; }
    //  [Column(TypeName = "date")]
    public DateOnly ReleaseDate { get; set; }
    // [Column("Plot", TypeName = "varchar(max)")]
    public string? Synopsis { get; set; }
    
    public Genre? Genre { get; set; }
    public int MainGenreId { get; set; }
}

public class MovieTitle
{
    public int Id { get; set; }
    public string? Title { get; set; }
}