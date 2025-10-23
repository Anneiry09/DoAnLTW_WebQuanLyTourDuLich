using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers // Đảm bảo namespace này đúng
{
    public class AuthorizeAdminAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            // 1. Kiểm tra xem session có tồn tại không
            var isAdmin = httpContext.Session["IsAdmin"];
            if (isAdmin == null)
            {
                return false; // Chưa đăng nhập, hoặc session mất
            }

            // 2. Kiểm tra xem có phải Admin không
            return (bool)isAdmin; // Trả về true nếu IsAdmin là true
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            // Nếu không phải Admin, ném về trang chủ
            filterContext.Result = new RedirectToRouteResult(
                new RouteValueDictionary(
                    new { controller = "Home", action = "Index" }
                ));
        }
    }
}