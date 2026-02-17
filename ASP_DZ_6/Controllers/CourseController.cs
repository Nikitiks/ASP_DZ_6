using ASP_DZ_6.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_DZ_6.Controllers
{
    public class CourseController : Controller
    {
        private static List<Course> courses = new List<Course>
        {
            new Course { Id = 1, Name = "Основы программирования", Price = 299.99m, isSubscribed = false },
            new Course { Id = 2, Name = "Изучение C#", Price = 399.00m, isSubscribed = false },
            new Course { Id = 3, Name = "Разработка веб-приложений", Price = 499.50m, isSubscribed = false },
            new Course { Id = 4, Name = "Асинхронное программирование", Price = 100.00m, isSubscribed = false }
        };
        public IActionResult Index()
        {
            return View(courses);
        }
        [HttpPost]
        public IActionResult Subscribe(int Id)
        {
            var course = courses.FirstOrDefault(c => c.Id == Id);
            if (course != null)
            {
                
                course.isSubscribed = !course.isSubscribed;

                
            }
            return RedirectToAction("Index");
        }
    }
}
