using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _89244020058_NguyenThanhHuy.Models;

public class Review
{
    public int ID { get; set; }

    [Required]
    [ForeignKey(nameof(Movie))]
    public int MovieID { get; set; }

    public virtual Movie Movie { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên người đánh giá")]
    [StringLength(100)]
    [Display(Name = "Tên của bạn")]
    public string ReviewerName { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn số sao")]
    [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao")]
    [Display(Name = "Số sao")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá")]
    [Display(Name = "Nhận xét")]
    public string Comment { get; set; }

    [Display(Name = "Ngày đánh giá")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
