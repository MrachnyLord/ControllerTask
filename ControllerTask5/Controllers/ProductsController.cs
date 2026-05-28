using ControllerTask5.Models.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ControllerTask5.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            var random = new Random();
            var products = new List<Product>();

            string[] sampleNames = { "Ноутбук", "Смартфон", "Навушники", "Монітор", "Клавіатура", "Мишка" };

            for (int i = 1; i <= 5; i++)
            {
                products.Add(new Product
                {
                    Id = i,
                    Name = $"{sampleNames[random.Next(sampleNames.Length)]} Model-{random.Next(10, 99)}",
                    Price = Math.Round((decimal)(random.NextDouble() * 1500 + 50), 2) // Випадкова ціна від 50 до 1550
                });
            }

            // Передача через ViewBag
            ViewBag.ProductsBag = products;

            // Передача через строго типізоване уявлення (як модель)
            return View(products);
        }
    }
}
