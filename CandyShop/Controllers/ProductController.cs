using CandyShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace CandyShop.Controllers
{
    public class ProductController : Controller
    {
        List<Product> prod = new List<Product>();

        public ProductController() {
            prod.Add(new Product("Карамелька Гусиные лапки",
                    "Вкусная сладкая полосатая конфетка с карамельным вкусом, вес в кг", 250));
            prod.Add(new Product("Батончик",
                "шоколадная конфета, вес в кг", 450));
            prod.Add(new Product("Мармелад",
                "малиновый вкус, вес в шт", 100));
            prod.Add(new Product("Вафли",
                "С молочным вкусом, вес в кг", 125));
            prod.Add(new Product("С ликером",
                "Конфеты для взрослых, вес в шт", 2500));
        }

        public IActionResult AllProducts()
        {
            return View(prod);
        }

        public IActionResult GetProduct(int id)
        {
            Product p=null;
            foreach (var item in prod)
            {
                if (item.Id == id) {p = item; break; }
            }
            //p = prod.Where(x => x.Id == id).ToList[0];
            return View(p);
        }

        //public string Index()
        //{
        //    return "<h1>страница товаров</h1>";
        //}
    }
}
