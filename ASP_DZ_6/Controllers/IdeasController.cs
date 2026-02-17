using ASP_DZ_6.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_DZ_6.Controllers
{
    public class IdeasController : Controller
    {
        static public List<Idea> ideas = new List<Idea>
        {
            new Idea { Id = 1, Title = "Улучшить общественный транспорт", Description = "Добавить больше автобусов в час пик.", Author = "Alice" },
            new Idea { Id = 2, Title = "Создать парковку для велосипедов", Description = "Установить стойки для велосипедов у входа в здание.", Author = "Bob" }
        };

        public IActionResult Index()
        {
            return View(ideas);
        }

        public IActionResult Details(int id)
        {
            Idea idea = ideas.FirstOrDefault(i => i.Id == id);
            if(idea != null)
            {
                return View(idea);
            }

            return View(nameof(Index));
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Idea model)
        {
            if (ModelState.IsValid)
            {
                model.Id = ideas.Any() ? ideas.Max(i => i.Id)+1 : 1;
                ideas.Add(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
