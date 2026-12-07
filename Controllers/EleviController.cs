using Microsoft.AspNetCore.Mvc;
using EvidentaElevilor.Models;

namespace EvidentaElevilor.Controllers
{
    public class EleviController : Controller
    {
        private static List<Elev> elevi = new List<Elev>
        {
            new Elev
            {
                Id = 1,
                Nume = "Popescu",
                Prenume = "Maria",
                DataNasterii = new DateTime(2008, 5, 15),
                Email = "maria@example.com",
                Clasa = "P-2311",
                Telefon = "069123456"
            },
            new Elev
            {
                Id = 2,
                Nume = "Rusu",
                Prenume = "Andrei",
                DataNasterii = new DateTime(2007, 8, 20),
                Email = "andrei@example.com",
                Clasa = "P-2312",
                Telefon = "068123456"
            }
        };

        public IActionResult Index()
        {
            return View(elevi);
        }

        public IActionResult Details(int id)
        {
            var elev = elevi.FirstOrDefault(e => e.Id == id);

            if (elev == null)
            {
                return NotFound();
            }

            return View(elev);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Elev elev)
        {
            if (ModelState.IsValid)
            {
                elev.Id = elevi.Count + 1;
                elevi.Add(elev);

                return RedirectToAction("Index");
            }

            return View(elev);
        }
    }
}