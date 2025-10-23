using DoAnLTW_WebQuanLyTourDuLich.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers
{
    public class AccountController : Controller
    {
        private Model1 db = new Model1();
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }
        // Thêm 3 Action này vào bên trong class AccountController

        // 1. ACTION HIỂN THỊ TRANG PROFILE (GET)
        // Trang này bắt buộc phải đăng nhập
        [Authorize]
        public ActionResult Profile()
        {
            // Lấy Username từ Session (do HomeController tạo ra)
            var username = Session["Username"]?.ToString();
            if (string.IsNullOrEmpty(username))
            {
                // Nếu mất session, đá về trang chủ
                return RedirectToAction("Index", "Home");
            }

            // 1. Lấy thông tin User
            var user = db.User_tour.FirstOrDefault(u => u.Username == username);
            if (user == null) return RedirectToAction("Index", "Home");

            // 2. Lấy thông tin Bookings
            var bookings = db.Bookings
                .Where(b => b.UserID == user.ID_user)
                .OrderByDescending(b => b.BookingDate)
                .Take(10) // Lấy 10 booking gần nhất
                .ToList();

            // 3. Lấy Thống kê
            var paidBookings = bookings.Where(b => b.Status == "PAID").ToList();

            // 4. Tạo ViewModel để "gói" dữ liệu
            var viewModel = new ProfileViewModel
            {
                UserInfo = user,
                RecentBookings = bookings,
                PaidCount = paidBookings.Count,
                PaidSum = paidBookings.Sum(b => b.TotalPrice)
            };

            // 5. Gửi ViewModel sang cho View
            return View(viewModel);
        }

        // 2. ACTION XỬ LÝ CẬP NHẬT PROFILE (POST)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        // SỬA LẠI: Thay vì nhận 3 chuỗi string, hãy nhận toàn bộ ViewModel
        public ActionResult UpdateProfile(ProfileViewModel viewModel)
        {
            // Lấy username của người đang đăng nhập
            var username = Session["Username"]?.ToString();

            // Tìm user gốc trong database
            var userInDb = db.User_tour.FirstOrDefault(u => u.Username == username);
            if (userInDb == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Kiểm tra xem dữ liệu gửi lên có hợp lệ không
            if (ModelState.IsValid)
            {
                // Cập nhật thông tin từ ViewModel (dữ liệu form)
                // vào đối tượng user lấy từ database
                userInDb.Full_name = viewModel.UserInfo.Full_name;
                userInDb.Email = viewModel.UserInfo.Email;
                userInDb.Phone = viewModel.UserInfo.Phone;

                // Đánh dấu là đã sửa
                db.Entry(userInDb).State = EntityState.Modified;

                // Chỉ sửa 3 trường này, không sửa các trường khác
                db.Entry(userInDb).Property("Pass_word").IsModified = false;
                db.Entry(userInDb).Property("IsAdmin").IsModified = false;
                //db.Entry(userInDb).Property("ID_user").IsModified = false; chỗ này do việc là một phần của khóa nên báo lỗi trong hàm save này note lại!!!
                db.Entry(userInDb).Property("Username").IsModified = false;

                db.SaveChanges();

                // Cập nhật lại Session để tên mới hiển thị trên icon
                Session["FullName"] = userInDb.Full_name;

                TempData["ProfileMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Profile");
            }

            // Nếu dữ liệu không hợp lệ (ví dụ: email sai định dạng)
            // Tải lại trang Profile với dữ liệu lỗi
            // (Cần phải tải lại bookings và stats, nếu không Model sẽ bị rỗng)
            var bookings = db.Bookings.Where(b => b.UserID == userInDb.ID_user).ToList();
            var paidBookings = bookings.Where(b => b.Status == "PAID").ToList();

            viewModel.RecentBookings = bookings;
            viewModel.PaidCount = paidBookings.Count;
            viewModel.PaidSum = paidBookings.Sum(b => b.TotalPrice);

            return View("Profile", viewModel);
        }
        // 3. ACTION XỬ LÝ ĐỔI MẬT KHẨU (POST)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string OldPassword, string NewPassword, string ConfirmPassword)
        {
            var username = Session["Username"]?.ToString();
            var user = db.User_tour.FirstOrDefault(u => u.Username == username);
            if (user == null) return RedirectToAction("Index", "Home");

            // 1. Kiểm tra mật khẩu cũ
            if (!System.Web.Helpers.Crypto.VerifyHashedPassword(user.Pass_word, OldPassword))
            {
                TempData["PasswordError"] = "Mật khẩu hiện tại không đúng.";
                return RedirectToAction("Profile");
            }

            // 2. Kiểm tra mật khẩu mới
            if (NewPassword.Length < 6)
            {
                TempData["PasswordError"] = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return RedirectToAction("Profile");
            }
            if (NewPassword != ConfirmPassword)
            {
                TempData["PasswordError"] = "Xác nhận mật khẩu mới không khớp.";
                return RedirectToAction("Profile");
            }

            // 3. Mọi thứ OK, hash và lưu mật khẩu mới
            user.Pass_word = System.Web.Helpers.Crypto.HashPassword(NewPassword);
            db.Entry(user).State = EntityState.Modified;
            db.SaveChanges();

            TempData["ProfileMessage"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }
    }
}