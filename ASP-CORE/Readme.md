# Huy Cinema – Website Đặt Vé & Quản Lý Phim (ASP.NET Core MVC)

Bài tập cá nhân môn **Phát triển ứng dụng TMĐT** – Xây dựng website thương mại điện tử bán vé/phim trực tuyến bằng **ASP.NET Core MVC (.NET 10)** và triển khai trên hosting **Somee**.

- **Sinh viên thực hiện:** Nguyễn Thành Huy
- **MSSV:** 89244020058
- **Website triển khai:** http://uehptudw89244020058.somee.com
- **Repository GitHub:** https://github.com/Huy462000/Baitapbackend

---

## 1. Mục tiêu dự án
Xây dựng một website cửa hàng phim trực tuyến hoàn chỉnh với giao diện thân thiện, hỗ trợ người dùng xem danh sách phim, xem chi tiết, đánh giá/bình luận, nhận đề xuất phim, thêm vào giỏ hàng và đặt hàng (Checkout), đồng thời cung cấp trang quản trị (Admin Dashboard) để dễ dàng quản lý dữ liệu.

## 2. Công nghệ sử dụng
- **Framework:** ASP.NET Core MVC (.NET 10 LTS)
- **Ngôn ngữ:** C#, HTML5, CSS3, JavaScript
- **ORM & CSDL:** Entity Framework Core 10, SQL Server (lưu trữ trên Somee)
- **Giao diện:** Bootstrap 5 (Responsive cho máy tính và điện thoại)
- **Quản lý phiên & Email:** ASP.NET Core Session, SMTP Gmail (App Password)
- **Công cụ:** Visual Studio Code, .NET 10 SDK, DBeaver, Git & GitHub

## 3. Các chức năng chính
- **Trang chủ & Phim nổi bật:** Hiển thị danh sách phim dạng lưới card (tối thiểu 5 phim thuộc 4 thể loại: *Hành động, Viễn Tưởng, Hoạt hình, Tình cảm*).
- **Quản lý Phim & Thể loại (CRUD):** Thêm, xem, sửa, xóa phim và thể loại; chọn thể loại trực tiếp bằng dropdown; kiểm tra dữ liệu đầu vào (Validation).
- **Upload hình ảnh:** Tải ảnh poster lưu vào `wwwroot/images`, tự động đặt tên tránh trùng lặp, có ảnh mặc định và giữ ảnh cũ khi chỉnh sửa không chọn ảnh mới.
- **Đề xuất & Đánh giá phim:** Gợi ý các phim cùng thể loại hoặc điểm cao trên trang chi tiết; cho phép người dùng chấm sao (1–5) và gửi bình luận, tự động tính lại điểm trung bình.
- **Giỏ hàng (Session):** Thêm phim vào giỏ, cập nhật số lượng, xóa sản phẩm, tính tổng tiền tự động và hiển thị tóm tắt giỏ hàng trên thanh menu.
- **Thanh toán (Checkout):** Nhập thông tin giao hàng, lưu đơn hàng vào bảng `HoaDons`, `ChiTietHoaDons`, `ShippingDetails` và gửi email xác nhận đơn hàng.
- **Trang Quản trị (Admin Dashboard):** Thống kê nhanh tổng số phim, tổng thể loại, tổng đơn hàng, tổng doanh thu và quản lý phim/thể loại/đơn hàng.

## 4. Cấu trúc thư mục
```text
ASP-CORE/
├── README.md
├── SourceCode/                  # Mã nguồn ASP.NET Core MVC
│   ├── Controllers/
│   ├── Data/
│   ├── Extension/
│   ├── Migrations/
│   ├── Models/
│   ├── Validation/
│   ├── Views/
│   ├── wwwroot/
│   ├── appsettings.example.json # File cấu hình mẫu (đã ẩn thông tin nhạy cảm)
│   └── Program.cs
├── Report/
│   └── BaiTap_CaNhan_ASP_CORE_LMS.docx
└── images/                      # Ảnh chụp màn hình minh chứng