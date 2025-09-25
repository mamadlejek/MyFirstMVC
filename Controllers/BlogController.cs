using Microsoft.AspNetCore.Mvc;

namespace MyFirstMVC.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            [Route("my-blog  ")]
            return View();
        }
    }
}
