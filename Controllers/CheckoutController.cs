using Microsoft.AspNetCore.Mvc;
using Group5ECommerceApp.Models;
using Newtonsoft.Json;

namespace Group5ECommerceApp.Controllers
{
    public class CheckoutController : Controller
    {
        private const string CartSessionKey = "Cart";

        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            var model = new CheckoutViewModel
            {
                CartItems = cart.Items,
                Subtotal = cart.Subtotal,
                Tax = cart.Tax,
                Total = cart.Total
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult PlaceOrder(CheckoutViewModel model)
        {
            var cart = GetCartFromSession();
            model.CartItems = cart.Items;
            model.Subtotal = cart.Subtotal;
            model.Tax = cart.Tax;
            model.Total = cart.Total;

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            // TODO: Save order to database using Entity Framework
            // Example:
            // var order = new Order { ... };
            // _dbContext.Orders.Add(order);
            // _dbContext.SaveChanges();

            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            return View();
        }

        private CartViewModel GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            CartViewModel cart;
            if (string.IsNullOrEmpty(cartJson))
            {
                cart = new CartViewModel { Items = new List<CartItemViewModel>() };
            }
            else
            {
                cart = JsonConvert.DeserializeObject<CartViewModel>(cartJson);
            }
            cart.Subtotal = cart.Items.Sum(i => i.Price * i.Quantity);
            cart.Tax = cart.Subtotal * 0.1m;
            cart.Total = cart.Subtotal + cart.Tax;
            return cart;
        }
    }
}
