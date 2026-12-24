namespace _89244020058_NguyenThanhHuy.Models;

public class MovieIndexViewModel
{
    public IList<Movie> Movies { get; set; } = new List<Movie>();
    public IList<Movie> FeaturedMovies { get; set; } = new List<Movie>();
}
