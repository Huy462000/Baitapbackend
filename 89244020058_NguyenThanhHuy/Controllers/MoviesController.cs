using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _89244020058_NguyenThanhHuy.Data;
using _89244020058_NguyenThanhHuy.Models;
using _89244020058_NguyenThanhHuy.Extension;
using System.Text;

namespace _89244020058_NguyenThanhHuy.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        // Lưu file ảnh vào wwwroot/images, trả về đường dẫn để lưu trong CSDL
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);
            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var model = new MovieIndexViewModel
            {
                Movies = await _context.Movies
                    .Include(movie => movie.GenreObj)
                    .OrderBy(movie => movie.Title)
                    .ToListAsync(),
                FeaturedMovies = await _context.Movies
                    .Include(movie => movie.GenreObj)
                    .OrderByDescending(movie => movie.Rated)
                    .ThenByDescending(movie => movie.ReleaseDate)
                    .Take(4)
                    .ToListAsync()
            };

            return View(model);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(item => item.GenreObj)
                .FirstOrDefaultAsync(item => item.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(await BuildMovieDetailsViewModelAsync(movie));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(
            [Bind("MovieID,ReviewerName,Rating,Comment")] Review review)
        {
            var movie = await _context.Movies
                .Include(item => item.GenreObj)
                .FirstOrDefaultAsync(item => item.ID == review.MovieID);
            if (movie == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                var invalidModel = await BuildMovieDetailsViewModelAsync(movie, review);
                return View("Details", invalidModel);
            }

            var existingRatings = await _context.Reviews
                .Where(item => item.MovieID == review.MovieID)
                .Select(item => item.Rating)
                .ToListAsync();
            existingRatings.Add(review.Rating);

            review.CreatedAt = DateTime.Now;
            movie.Rated = existingRatings.Average();
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            TempData["ReviewSuccess"] = "Cảm ơn bạn đã gửi đánh giá!";
            return RedirectToAction(nameof(Details), new { id = review.MovieID });
        }

        private async Task<MovieDetailsViewModel> BuildMovieDetailsViewModelAsync(
            Movie movie, Review reviewDraft = null)
        {
            var recommendations = new List<Movie>();
            if (movie.GenreID.HasValue)
            {
                recommendations = await _context.Movies
                    .Include(item => item.GenreObj)
                    .Where(item => item.ID != movie.ID && item.GenreID == movie.GenreID)
                    .OrderByDescending(item => item.Rated)
                    .ThenByDescending(item => item.ReleaseDate)
                    .Take(4)
                    .ToListAsync();
            }

            if (recommendations.Count < 4)
            {
                var excludedIds = recommendations.Select(item => item.ID).Append(movie.ID).ToList();
                var additionalMovies = await _context.Movies
                    .Include(item => item.GenreObj)
                    .Where(item => !excludedIds.Contains(item.ID))
                    .OrderByDescending(item => item.Rated)
                    .ThenByDescending(item => item.ReleaseDate)
                    .Take(4 - recommendations.Count)
                    .ToListAsync();
                recommendations.AddRange(additionalMovies);
            }

            return new MovieDetailsViewModel
            {
                Movie = movie,
                RecommendedMovies = recommendations,
                Reviews = await _context.Reviews
                    .Where(review => review.MovieID == movie.ID)
                    .OrderByDescending(review => review.CreatedAt)
                    .ToListAsync(),
                ReviewDraft = reviewDraft ?? new Review { MovieID = movie.ID }
            };
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            movie.Genre = movie.GenreID?.ToString();
            if (ModelState.IsValid)
            {
                // Không upload thì dùng ảnh mặc định
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            movie.Genre = movie.GenreID?.ToString();
            if (ModelState.IsValid)
            {
                var existingMovie = await _context.Movies.FindAsync(id);
                if (existingMovie == null)
                {
                    return NotFound();
                }

                existingMovie.Title = movie.Title;
                existingMovie.Summary = movie.Summary;
                existingMovie.ReleaseDate = movie.ReleaseDate;
                existingMovie.GenreID = movie.GenreID;
                existingMovie.Genre = movie.Genre;
                existingMovie.Price = movie.Price;
                existingMovie.Rated = movie.Rated;

                var newPath = await SaveImageAsync(movie.PictureUpload);
                if (newPath != null)
                {
                    existingMovie.PicturePath = newPath;
                }
                else if (string.IsNullOrEmpty(existingMovie.PicturePath))
                {
                    existingMovie.PicturePath = "/images/no-image.jpg";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            movie.PicturePath = await _context.Movies
                .Where(existing => existing.ID == id)
                .Select(existing => existing.PicturePath)
                .FirstOrDefaultAsync();
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
        public ActionResult AddToCart(int id)
        {
            // Kiểm tra Id movie tồn tại hay không
            var movie = _context.Movies.Where(x => x.ID == id).FirstOrDefault();
            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == id).FirstOrDefault();
            if (chiTietHoaDon == null)
            {
                chiTietHoaDon = new ChiTietHoaDon();
                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;
                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return View(hoaDon);
        }

        public ActionResult Cart()
        {
            return View("AddToCart", HttpContext.Session.Get<HoaDon>("HoaDon"));
        }

        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == maMovies).FirstOrDefault();
            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }
            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return View("AddToCart", hoaDon);
        }
        public ActionResult Checkout()
        {
            return View(new ShippingDetail());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(ShippingDetail detail)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon.ChiTietHoaDons.Count == 0)
            {
                ModelState.AddModelError("", "Sorry, your cart is empty!");
            }

            if (ModelState.IsValid)
            {
                // Lưu đơn hàng vào CSDL trên Somee
                var order = new HoaDon { NgayLap = DateTime.Now, TongTien = hoaDon.TongTien };
                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    order.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = ct.MaMovie, SoLuong = ct.SoLuong });
                }
                _context.HoaDons.Add(order);
                _context.ShippingDetails.Add(detail);
                await _context.SaveChangesAsync();

                // Soạn nội dung email (HtmlEncode để tránh chèn mã HTML)
                Func<string, string> enc = System.Net.WebUtility.HtmlEncode;
                StringBuilder body = new StringBuilder()
                    .AppendLine("<p>A new order has been submitted</p><hr />")
                    .AppendLine("<p>Items:</p><ul>");

                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    var subtotal = ct.MovieObj.Price * ct.SoLuong;
                    body.AppendLine($"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)} (subtotal: {subtotal:N0})</li>");
                }

                body.AppendLine("</ul>")
                    .AppendLine($"<p>Total order value: {hoaDon.TongTien:N0}</p><hr />")
                    .AppendLine($"<p>Ship to:<br/>{enc(detail.Name)}<br/>{enc(detail.Address)}<br/>{enc(detail.Mobile)}</p>");

                var gmail = _config["Email:Address"];
                var appPassword = _config["Email:AppPassword"];
                await EmailServiceNew.SendMailGoogleSmtp(gmail, detail.Email, "New order submitted!",
                    body.ToString(), gmail, appPassword);

                HttpContext.Session.Remove("HoaDon");
                return View("CheckoutCompleted");
            }

            return View(detail);
        }
    }
}