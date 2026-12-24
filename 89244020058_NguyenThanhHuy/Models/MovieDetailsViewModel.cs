namespace _89244020058_NguyenThanhHuy.Models;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; }
    public IList<Movie> RecommendedMovies { get; set; } = new List<Movie>();
    public IList<Review> Reviews { get; set; } = new List<Review>();
    public Review ReviewDraft { get; set; } = new Review();
}
