using DoAnLTW_WebQuanLyTourDuLich.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;
using System.Net.Mail;
using System.Net;
using System.Configuration; // Để đọc Web.config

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
        // GET: /Account/ForgotPassword
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string email)
        {
            // 1. Tìm user bằng email
            var user = db.User_tour.FirstOrDefault(u => u.Email == email);

            // 2. Chỉ xử lý (tạo token, gửi mail) nếu user tồn tại
            if (user != null)
            {
                try
                {
                    // Tạo Token và cập nhật DB
                    string token = Guid.NewGuid().ToString("N");
                    user.ResetPasswordToken = token;
                    user.ResetPasswordTokenExpiry = DateTime.Now.AddMinutes(5); // Thời hạn 5 phút
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();

                    // Tạo link và gửi email
                    var resetLink = Url.Action("ResetPassword", "Account",
                        new { token = token }, Request.Url.Scheme);

                    SendResetEmail(user.Email, resetLink);
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi gửi mail ở đây nếu cần, nhưng KHÔNG báo lỗi chi tiết cho người dùng
                    // Logger.LogError("Lỗi gửi mail quên mật khẩu cho " + email, ex); 
                }
            }

            // 3. Bất kể user có tồn tại hay không, hoặc gửi mail có lỗi hay không,
            //    LUÔN trả về cùng một thông báo chung chung.
            ViewBag.Message = "Nếu email bạn nhập tồn tại trong hệ thống, một link khôi phục mật khẩu đã được gửi đi. Vui lòng kiểm tra hộp thư (cả mục Spam).";

            return View(); // Trả lại form Quên mật khẩu kèm thông báo chung chung
        }

        // HÀM GỬI EMAIL (dùng riêng tư trong Controller này)
        private void SendResetEmail(string toEmail, string resetLink)
        {
            // Đọc cài đặt từ Web.config
            var fromEmail = ConfigurationManager.AppSettings["SmtpUser"];
            var fromPassword = ConfigurationManager.AppSettings["SmtpPass"];

            var smtpClient = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(fromEmail, fromPassword),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail, "Anneiry Admin"),
                Subject = "Khôi phục mật khẩu tài khoản Travel",
                Body = $"<p>Bạn đã yêu cầu khôi phục mật khẩu.</p>" +
                       $"<p>Vui lòng bấm vào link sau để đặt mật khẩu mới (link có hiệu lực 1 giờ):</p>" +
                       $"<a href='{resetLink}'>{resetLink}</a>",
                IsBodyHtml = true,
            };
            mailMessage.To.Add(toEmail);

            smtpClient.Send(mailMessage);
        }

        // GET: /Account/ResetPassword
[AllowAnonymous]
public ActionResult ResetPassword(string token)
{
    // 1. Tìm user bằng token
    var user = db.User_tour.FirstOrDefault(u => 
        u.ResetPasswordToken == token && 
        u.ResetPasswordTokenExpiry > DateTime.Now); // 2. Đảm bảo token còn hạn

    if (user == null)
    {
        // Nếu token sai hoặc hết hạn
        TempData["LoginError"] = "Link khôi phục không hợp lệ hoặc đã hết hạn.";
        return RedirectToAction("Index", "Home");
    }

    // Gửi token sang View để lưu vào hidden field
    ViewBag.Token = token;
    return View();
}

// POST: /Account/ResetPassword
[HttpPost]
[AllowAnonymous]
[ValidateAntiForgeryToken]
public ActionResult ResetPassword(string token, string NewPassword, string ConfirmPassword)
{
    if (NewPassword != ConfirmPassword)
    {
        ViewBag.Token = token;
        ViewBag.Error = "Mật khẩu xác nhận không khớp.";
        return View();
    }

    // 1. Tìm lại user (kiểm tra lần nữa)
    var user = db.User_tour.FirstOrDefault(u => 
        u.ResetPasswordToken == token && 
        u.ResetPasswordTokenExpiry > DateTime.Now);

    if (user == null)
    {
        TempData["LoginError"] = "Link khôi phục không hợp lệ hoặc đã hết hạn.";
        return RedirectToAction("Index", "Home");
    }

    // 2. Mọi thứ OK, hash mật khẩu mới
    user.Pass_word = System.Web.Helpers.Crypto.HashPassword(NewPassword);

    // 3. Xóa token (để không bị dùng lại)
    user.ResetPasswordToken = null;
    user.ResetPasswordTokenExpiry = null;

    db.Entry(user).State = EntityState.Modified;
    db.SaveChanges();

    TempData["RegisterSuccess"] = "Đổi mật khẩu thành công! Hãy đăng nhập.";
    return RedirectToAction("Index", "Home");
}
    }
}