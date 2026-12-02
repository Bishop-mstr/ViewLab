using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ViewLab.Controllers
{
    public class TasksController : Controller
    {
        private readonly List<string> _supermarkets = new()
        {
            "ATB",
            "Silpo",
            "Fora",
            "Novus",
            "Metro"
        };

        private readonly Dictionary<string, int> _shoppingList = new()
        {
            { "Milk", 2 },
            { "Bread", 1 },
            { "Apples", 5 },
            { "Coffee", 1 },
            { "Cheese", 3 }
        };

        public IActionResult SprintTasks()
        {
            return View();
        }

        public IActionResult Greetings()
        {
            return View();
        }

        public IActionResult ProductInfo()
        {
            return View();
        }

        public IActionResult SuperMarkets()
        {
            ViewBag.SuperMarkets = _supermarkets;
            return View();
        }

        public IActionResult ShoppingList()
        {
            return View(_shoppingList);
        }

        [HttpGet]
        public IActionResult ShoppingCart()
        {
            PopulateShoppingCartViewBag();
            return View();
        }

        [HttpPost]
        public IActionResult ShoppingCart(
            string fullName,
            string address,
            string supermarket,
            string deliveryDate,
            List<string>? products)
        {
            PopulateShoppingCartViewBag();

            string selectedProducts = (products != null && products.Count > 0)
                ? string.Join(", ", products)
                : "No products selected";

            ViewBag.Result = $"Your products ({selectedProducts}) will be shipped from {supermarket} " +
                             $"to {address} on {deliveryDate}. Bon Appetit, {fullName}!";

            return View();
        }

        private void PopulateShoppingCartViewBag()
        {
            ViewBag.SuperMarkets = new SelectList(_supermarkets);
            ViewBag.ProductKeys = _shoppingList.Keys.ToList();
            ViewBag.DeliveryDates = new List<string>
            {
                DateTime.Today.ToString("dd.MM.yyyy"),
                DateTime.Today.AddDays(1).ToString("dd.MM.yyyy"),
                DateTime.Today.AddDays(2).ToString("dd.MM.yyyy")
            };
        }
    }
}