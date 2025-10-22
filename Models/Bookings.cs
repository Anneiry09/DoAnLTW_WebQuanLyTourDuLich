using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnLTW_WebQuanLyTourDuLich.Models
{
    public class Bookings
    {
        [Key]
        public int BookingID { get; set; } // Khóa chính của bảng Đặt tour

        // === Liên kết 1: Khóa ngoại tới Bảng User ===
        [Required]
        [StringLength(10)] // Phải khớp với kiểu varchar(10) của ID_user
        [Column("ID_user")] // Tên cột trong DB
        public string UserID { get; set; }

        [ForeignKey("UserID")]
        public virtual User_tour User_tour { get; set; } // Liên kết Navigation


        // === Liên kết 2: Khóa ngoại tới Bảng Tour ===
        [Required]
        [Column("TourID")] // Tên cột trong DB
        public int TourID { get; set; }

        [ForeignKey("TourID")]
        public virtual Tours Tour { get; set; } // Liên kết Navigation


        // === Các thông tin khác của lần đặt tour ===
        [Required]
        public int NumberOfPeople { get; set; } // Số người đi

        [Required]
        public decimal TotalPrice { get; set; } // Tổng tiền (có thể = Tour.BasePrice * NumberOfPeople)

        public DateTime BookingDate { get; set; } // Ngày người dùng đặt tour

        [StringLength(50)]
        public string Status { get; set; } // Trạng thái (VD: "Đã xác nhận", "Chờ thanh toán")
    }
}