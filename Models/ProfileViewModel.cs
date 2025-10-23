using System.Collections.Generic;

namespace DoAnLTW_WebQuanLyTourDuLich.Models
{
    // Lớp này dùng để "gói" tất cả dữ liệu cần cho trang Profile
    public class ProfileViewModel
    {
        // 1. Thông tin user
        public User_tour UserInfo { get; set; }

        // 2. Danh sách booking
        public List<Bookings> RecentBookings { get; set; }

        // 3. Thống kê
        public int PaidCount { get; set; }
        public decimal PaidSum { get; set; }
    }
}