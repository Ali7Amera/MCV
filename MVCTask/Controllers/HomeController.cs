using Microsoft.AspNetCore.Mvc;
using MVCTask.Repositories.Interfaces;

namespace MVCTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly INotificationRepository _notifRepo;

        public HomeController(IProductRepository productRepo, INotificationRepository notifRepo)
        {
            _productRepo  = productRepo;
            _notifRepo    = notifRepo;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts  = (await _productRepo.GetAllAsync()).Count();
            ViewBag.LowStockCount  = (await _productRepo.GetLowStockAsync()).Count();
            ViewBag.UnreadNotifs   = await _notifRepo.GetUnreadCountAsync();
            return View();
        }
    }
}
