using ControllerTask.Models.UserInfoModel;
using Microsoft.AspNetCore.Mvc;

namespace ControllerTask.Controllers
{
    public class InfoController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            string remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            string userAgent = HttpContext.Request.Headers["User-Agent"].ToString();

            if (remoteIp == "::1")
            {
                remoteIp = "127.0.0.1 (Локальный хост)";
            }

            var model = new UserInfoModel
            {
                IpAddress = remoteIp ?? "Неопределено",
                Browser = !string.IsNullOrEmpty(userAgent) ? userAgent : "Неизвестный браузер"
            };

            return View(model);
        }
    }
}
