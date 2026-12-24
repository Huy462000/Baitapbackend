using System.ComponentModel.DataAnnotations;

namespace _89244020058_NguyenThanhHuy.Models;

public class Genre
{
    [Key]
    public int ID { get; set; }

    [Display(Name = "Tên")]
    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    public virtual ICollection<Movie> Movies { get; set; }
}