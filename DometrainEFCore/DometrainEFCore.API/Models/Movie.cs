using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DometrainEFCore.API.Models;

[Table("Pictures")]
public class Movie
{
    [Key]
    public Guid Identifier { get; set; }
    //Datannotation
    [MaxLength(128)]
    [Column(TypeName = "varchar")]
    public string? Title { get; set; }
    [Column(TypeName = "date")]
    public DateOnly ReleaseDate { get; set; }
    [Column("Plot", TypeName = "varchar(max)")]
    public string? Synopsis { get; set; }
}

public class MovieTitle
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
}