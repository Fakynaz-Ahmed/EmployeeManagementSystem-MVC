using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        #region Index
        public IActionResult Index()
        {
            return View();
        } 
        #endregion
    }
}
