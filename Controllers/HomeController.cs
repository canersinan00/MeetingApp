using MeetingApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeetingApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            int hour = DateTime.Now.Hour;

            // ViewBag.Hello = hour >12 ? "İyi Günler" : "Günaydın";
            // ViewBag.UserName = "Caner";

            ViewData["Hello"]= hour > 12 ? "İyi Günler" : "Günaydın";
            int UserCount = Repository.Users.Where(info => info.WillAttend == true).Count();
           // ViewData["UserName"] = "Caner";

            var meetingInfo = new MeetingInfo
            {
                Id = 1,
                Location = "İstanbul",
                Date = new DateTime(2025, 10, 15, 20, 30, 0),
                NumberOfPeople = UserCount
            };

            return View(meetingInfo);
        }
    }
}