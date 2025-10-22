using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnLTW_WebQuanLyTourDuLich.Models
{
    // Tên class này phải khớp với tên bảng trong DB của bạn (ví dụ: dbo.Tours)
    public partial class Tours
    {
        public Tours()
        {
            this.Bookings = new HashSet<Bookings>(); // Khởi tạo danh sách
        }

        [Key] // Đánh dấu đây là khóa chính
        public int TourID { get; set; }

        [Required] // Bắt buộc nhập
        [StringLength(200)]
        public string Name { get; set; } // Tên tour

        public string Description { get; set; } // Mô tả

        [Required]
        public decimal BasePrice { get; set; } // Giá

        public DateTime StartDate { get; set; } // Ngày khởi hành

        public int DurationDays { get; set; } // Số ngày

        public string DeparturePoint { get; set; } // Nơi khởi hành

        public int AvailableSlots { get; set; } // Số chỗ còn nhận

        // Đây là cột quan trọng cho câu hỏi của bạn
        [StringLength(500)]
        public string ImageUrl { get; set; } // Chỉ lưu đường dẫn tới ảnh

        // Khóa ngoại liên kết với Bảng Destinations (Điểm đến)
        public int DestinationID { get; set; }

        [ForeignKey("DestinationID")]
        public virtual Destinations Destinations { get; set; }
        public virtual ICollection<Bookings> Bookings { get; set; }
        // (Bạn cũng cần tạo class Destinations.cs tương tự)
    }
}