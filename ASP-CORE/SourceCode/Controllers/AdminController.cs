using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _89244020058_NguyenThanhHuy.Data;
using _89244020058_NguyenThanhHuy.Models;

namespace _89244020058_NguyenThanhHuy.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            TotalMovies = await _context.Movies.CountAsync(),
            TotalGenres = await _context.Genres.CountAsync(),
            TotalOrders = await _context.HoaDons.CountAsync(),
            TotalRevenue = await _context.HoaDons.SumAsync(order => (decimal?)order.TongTien) ?? 0m,
            Movies = await _context.Movies
                .Include(movie => movie.GenreObj)
                .OrderBy(movie => movie.Title)
                .ToListAsync(),
            Genres = await _context.Genres
                .Include(genre => genre.Movies)
                .OrderBy(genre => genre.Name)
                .ToListAsync(),
            Orders = await _context.HoaDons
                .OrderByDescending(order => order.NgayLap)
                .ToListAsync(),
            Reviews = await _context.Reviews
                .Include(review => review.Movie)
                .OrderByDescending(review => review.CreatedAt)
                .ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(review.MovieID);
        if (movie == null)
        {
            return NotFound();
        }

        var remainingRatings = await _context.Reviews
            .Where(item => item.MovieID == review.MovieID && item.ID != review.ID)
            .Select(item => item.Rating)
            .ToListAsync();

        movie.Rated = remainingRatings.Count == 0 ? 0 : remainingRatings.Average();
        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> OrderDetails(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.HoaDons
            .Include(item => item.ChiTietHoaDons)
            .ThenInclude(detail => detail.MovieObj)
            .FirstOrDefaultAsync(item => item.MaHoaDon == id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}
