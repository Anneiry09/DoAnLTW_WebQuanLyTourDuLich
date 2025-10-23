using DoAnLTW_WebQuanLyTourDuLich.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers
{
    public class HomeController : Controller
    {
        private Model1 db = new Model1();

        // 1. THÊM [AllowAnonymous]
        // Cho phép người lạ xem trang chủ
        [AllowAnonymous]
        public ActionResult Index()
        {
            if (TempData["RegisterError"] != null)
            {
                ViewBag.RegisterError = TempData["RegisterError"].ToString();
            }
            if (TempData["LoginError"] != null)
            {
                ViewBag.LoginError = TempData["LoginError"].ToString();
            }
            return View();
        }

        // 2. THÊM [HttpPost] VÀ [AllowAnonymous]
        // Cho phép người lạ POST dữ liệu đăng ký
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Register(string fullName, string username, string email, string phone, string password, string confirm)
        {
            if (password != confirm)
            {
                TempData["RegisterError"] = "Mật khẩu xác nhận không khớp.";
                return RedirectToAction("Index");
            }
            if (db.User_tour.Any(u => u.Email == email))
            {
                TempData["RegisterError"] = "Email này đã được sử dụng. Vui lòng đăng nhập.";
                return RedirectToAction("Index");
            }

            var newUser = new User_tour
            {
                ID_user = Guid.NewGuid().ToString("N").Substring(0, 10),
                Full_name = fullName,
                Email = email,
                Phone = int.TryParse(phone, out int p) ? p : 0, // <-- Sửa lại thành 'string' (như đã nói ở bước trước)
                Username = username,
                Pass_word = System.Web.Helpers.Crypto.HashPassword(password),
                IsAdmin = false // Mặc định là user thường
            };

            db.User_tour.Add(newUser);
            db.SaveChanges();

            TempData["RegisterSuccess"] = "Đăng ký thành công! Hãy đăng nhập.";
            return RedirectToAction("Index");
        }


        // 3. THÊM [HttpPost] VÀ [AllowAnonymous]
        // Cho phép người lạ POST dữ liệu đăng nhập
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(string username, string password)
        {
            var user = db.User_tour.FirstOrDefault(u => u.Email == username || u.Username == username);

            if (user != null && System.Web.Helpers.Crypto.VerifyHashedPassword(user.Pass_word, password))
            {
                // Đăng nhập thành công!
                // Tạo vé xác thực
                FormsAuthentication.SetAuthCookie(user.Username, false);

                // Lưu session
                Session["Username"] = user.Username;
                Session["FullName"] = user.Full_name;
                Session["IsAdmin"] = user.IsAdmin;

                if (user.IsAdmin == true)
                {
                    return RedirectToAction("Index", "AdminTour");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                TempData["LoginError"] = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return RedirectToAction("Index");
            }
        }

        // 4. THÊM [HttpPost]
        // (Giả sử _Layout.cshtml của bạn dùng Form POST để Logout)
        [HttpPost]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            TempData.Clear();
            return RedirectToAction("Index");
        }

        // ... (Các action About, Contact nếu có) ...

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}