namespace _89244020058_NguyenThanhHuy.Models;

public class AdminDashboardViewModel
{
    public int TotalMovies { get; set; }
    public int TotalGenres { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public IList<Movie> Movies { get; set; } = new List<Movie>();
    public IList<Genre> Genres { get; set; } = new List<Genre>();
    public IList<HoaDon> Orders { get; set; } = new List<HoaDon>();
    public IList<Review> Reviews { get; set; } = new List<Review>();
}
