using Microsoft.AspNetCore.Mvc;
using Group5ECommerceApp.Models;
using Newtonsoft.Json;

namespace Group5ECommerceApp.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "Cart";

        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        [HttpPost]
        public IActionResult Increase(int id)
        {
            var cart = GetCartFromSession();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == id);
            if (item != null)
            {
                item.Quantity++;
            }
            SaveCartToSession(cart);
            return Ok();
        }

        [HttpPost]
        public IActionResult Decrease(int id)
        {
            var cart = GetCartFromSession();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == id);
            if (item != null && item.Quantity > 1)
            {
                item.Quantity--;
            }
            SaveCartToSession(cart);
            return Ok();
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            var cart = GetCartFromSession();
            cart.Items.RemoveAll(i => i.ProductId == id);
            SaveCartToSession(cart);
            return RedirectToAction("Index");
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

        private void SaveCartToSession(CartViewModel cart)
        {
            var cartJson = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }
    }
}
