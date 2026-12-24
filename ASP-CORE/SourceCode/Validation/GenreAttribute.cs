using System.ComponentModel.DataAnnotations;
using _89244020058_NguyenThanhHuy.Data;

namespace _89244020058_NguyenThanhHuy.Validation;

public class GenreAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null || !int.TryParse(value.ToString(), out var genreID))
        {
            return new ValidationResult(ErrorMessage ?? "Vui lòng chọn thể loại");
        }
        var context = (ApplicationDbContext)validationContext
            .GetService(typeof(ApplicationDbContext));
        if (context.Genres.Any(x => x.ID == genreID))
        {
            return ValidationResult.Success;
        }
        return new ValidationResult(ErrorMessage ?? "Thể loại không tồn tại");
    }
}