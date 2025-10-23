using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DoAnLTW_WebQuanLyTourDuLich.Models;

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers.Admin
{
    public class AdminUserController : Controller
    {
        private Model1 db = new Model1();

        // GET: AdminUser
        public ActionResult Index()
        {
            return View(db.User_tour.ToList());
        }

        // GET: AdminUser/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User_tour user_tour = db.User_tour.Find(id);
            if (user_tour == null)
            {
                return HttpNotFound();
            }
            return View(user_tour);
        }

        // GET: AdminUser/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminUser/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        // Sửa lại hàm Create [HttpPost] trong AdminUserController.cs

        [HttpPost]
        [ValidateAntiForgeryToken]
        // 1. Sửa lại [Bind]: Bỏ "ID_user" và "Pass_word" ra.
        //    Chúng ta sẽ xử lý chúng thủ công.
        public ActionResult Create([Bind(Include = "Username,Full_name,Email,Phone,IsAdmin")] User_tour user_tour, string Pass_word)
        // 2. Thêm tham số "string Pass_word" riêng
        {
            try
            {
                // 3. Kiểm tra mật khẩu (bắt buộc khi tạo mới)
                if (string.IsNullOrWhiteSpace(Pass_word))
                {
                    ModelState.AddModelError("Pass_word", "Mật khẩu là bắt buộc khi tạo người dùng mới.");
                }

                if (ModelState.IsValid)
                {
                    // 4. Tạo ID_user thủ công (giống hệt HomeController)
                    user_tour.ID_user = Guid.NewGuid().ToString("N").Substring(0, 10);

                    // 5. Mã hóa mật khẩu (dùng hàm giống hệt HomeController)
                    user_tour.Pass_word = System.Web.Helpers.Crypto.HashPassword(Pass_word);

                    // 6. Lưu người dùng mới vào DB
                    db.User_tour.Add(user_tour);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi (ví dụ: trùng email, trùng username)
                ModelState.AddModelError("", "Đã xảy ra lỗi khi tạo tài khoản: " + ex.Message);
            }

            // Nếu có lỗi, trả lại form
            return View(user_tour);
        }

        // GET: AdminUser/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User_tour user_tour = db.User_tour.Find(id);
            if (user_tour == null)
            {
                return HttpNotFound();
            }
            return View(user_tour);
        }

        // POST: AdminUser/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Thêm tham số "string NewPassword" vào
        public ActionResult Edit([Bind(Include = "ID_user,Username,Pass_word,Full_name,Email,Phone,IsAdmin")] User_tour user_tour, string NewPassword)
        {
            if (ModelState.IsValid)
            {
                // === LOGIC XỬ LÝ MẬT KHẨU MỚI ===
                if (!string.IsNullOrWhiteSpace(NewPassword))
                {
                    // 1. Nếu Admin có nhập mật khẩu mới
                    // 2. Mã hóa mật khẩu mới đó (dùng hàm của HomeController)
                    user_tour.Pass_word = System.Web.Helpers.Crypto.HashPassword(NewPassword);
                }
                else
                {
                    // 3. Nếu Admin để trống
                    // 4. Báo cho EF "Đừng cập nhật cột Pass_word"
                    db.Entry(user_tour).Property("Pass_word").IsModified = false;
                }
                // ===================================

                db.Entry(user_tour).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(user_tour);
        }

        // GET: AdminUser/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User_tour user_tour = db.User_tour.Find(id);
            if (user_tour == null)
            {
                return HttpNotFound();
            }
            return View(user_tour);
        }

        // POST: AdminUser/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            User_tour user_tour = db.User_tour.Find(id);
            db.User_tour.Remove(user_tour);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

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
