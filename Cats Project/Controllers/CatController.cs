using System.Diagnostics;
using Cats_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cats_Project.Controllers
{
    public class CatController : Controller
    {
        private readonly ILogger<CatController> _logger;
        private readonly CatsProjectDbContext _context;

        public CatController(ILogger<CatController> logger, CatsProjectDbContext context)
        {
            _logger = logger;
            _context=context;
        }

        [HttpGet("/")]
        public IActionResult Index()
        {
            var cats = _context.Cats.ToList();
            return View("Index", cats);
        }

        [HttpGet("/cats/{id}")]
        public IActionResult Details(int id)
        {
            var cat = _context.Cats.FirstOrDefault(x => x.Id == id);
            if (cat == null) return NotFound();

            return View("CatDetails", cat);
        }

        public IActionResult CatAdd(int? id)
        {
            if (id == null)
            {
                return View(new Cat());
            }
            var cat = _context.Cats.SingleOrDefault(e => e.Id == id);
            if (cat == null) return NotFound();
            return View(cat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CatAddForm(Cat model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Types = _context.Cats.ToList();
                return View("CatAdd", model);
            }
            if (model.Id == 0)
            {

                _context.Cats.Add(model);
            }
            else
            {
                var existing = _context.Cats.SingleOrDefault(x => x.Id == model.Id);
                if (existing == null) return NotFound();
                existing.Name = model.Name;
                existing.Age = model.Age;
                existing.Breed = model.Breed;
                existing.ImageUrl = model.ImageUrl;

            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
