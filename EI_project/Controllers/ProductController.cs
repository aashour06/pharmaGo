using EI_project.Models;
using Microsoft.AspNetCore.Mvc;

namespace EI_project.Controllers
{
    public class ProductController:Controller
    {
        public IActionResult Index()
        {
            var products = new List<product>
        {
            new() { Id = 1, Name = "Laptop", Price = 25000 },
            new() { Id = 2, Name = "Keyboard", Price = 800 }
        };
            return View(products);
        }
    }
}
