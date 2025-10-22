using System;
using System.Collections.Generic; // Cần cho ICollection
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnLTW_WebQuanLyTourDuLich.Models
{
    // Tên class này phải khớp với tên bảng trong DB (ví dụ: dbo.Destinations)
    public partial class Destinations
    {
        // Hàm khởi tạo (constructor) để khởi tạo danh sách Tour
        public Destinations()
        {
            this.Tours = new HashSet<Tours>();
        }

        [Key] // Đánh dấu đây là khóa chính
        public int DestinationID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } // Tên điểm đến (VD: Vịnh Hạ Long)

        public string Description { get; set; } // Mô tả ngắn

        [StringLength(500)]
        public string ImageUrl { get; set; } // Ảnh đại diện cho điểm đến

        // Đây là "mối quan hệ"
        // Một Destination (Điểm đến) có thể có NHIỀU Tours (Tour)
        public virtual ICollection<Tours> Tours { get; set; }
    }
}