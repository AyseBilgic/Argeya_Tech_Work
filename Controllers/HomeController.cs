using Microsoft.AspNetCore.Mvc;
using IletisimProjesi.Data;
using IletisimProjesi.Models;

namespace IletisimProjesi.Controllers
{
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _context;

        public HomeController(UygulamaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(IletisimFormu model)
        {
            if (ModelState.IsValid)
            {
                _context.IletisimFormlari.Add(model);
                _context.SaveChanges();
        // Başarı mesajını TempData ile gönderiyoruz
        TempData["Success"] = "Mesajınız başarıyla iletildi!"; 
        return RedirectToAction("Index");
    }
    return View(model);
}
    }
}