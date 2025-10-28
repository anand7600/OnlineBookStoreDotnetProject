using Microsoft.AspNetCore.Mvc;
using BookStoreApp.Models;
using BookStoreApp.Services;
using BookStoreApp.Extensions;

namespace BookStoreApp.Controllers
{
    public class CartController : Controller
    {
        private readonly IBookService _bookService;
        private const string CartSessionKey = "Cart";

        public CartController(IBookService bookService)
        {
            _bookService = bookService;
        }

        private ShoppingCart GetCart()
        {
            return HttpContext.Session.GetObject<ShoppingCart>(CartSessionKey) ?? new ShoppingCart();
        }

        private void SaveCart(ShoppingCart cart)
        {
            HttpContext.Session.SetObject(CartSessionKey, cart);
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            var cartViewModel = new List<(Book Book, int Quantity)>();
            
            foreach(var item in cart.Items)
            {
                var book = _bookService.GetBookById(item.BookId);
                if (book != null)
                {
                    cartViewModel.Add((book, item.Quantity));
                }
            }

            ViewBag.TotalItems = cart.TotalItems;
            ViewBag.TotalPrice = cartViewModel.Sum(x => x.Book.Price * x.Quantity);
            
            return View(cartViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int bookId, int quantity = 1)
        {
            var book = _bookService.GetBookById(bookId);
            if (book == null)
                return NotFound();

            var cart = GetCart();
            cart.AddItem(bookId, quantity);
            SaveCart(cart);

            TempData["Message"] = $"{book.Title} has been added to your cart.";
            
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int bookId)
        {
            var cart = GetCart();
            cart.RemoveItem(bookId);
            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(int bookId, int quantity)
        {
            var cart = GetCart();
            cart.UpdateQuantity(bookId, quantity);
            SaveCart(cart);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Checkout()
        {
            var username = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Cart/Checkout" });
            }

            var cart = GetCart();
            if (cart.IsEmpty)
            {
                return RedirectToAction(nameof(Index));
            }

            var cartViewModel = new List<(Book Book, int Quantity)>();
            decimal totalPrice = 0;

            foreach (var item in cart.Items)
            {
                var book = _bookService.GetBookById(item.BookId);
                if (book != null)
                {
                    cartViewModel.Add((book, item.Quantity));
                    totalPrice += book.Price * item.Quantity;
                }
            }

            ViewBag.TotalPrice = totalPrice;
            ViewBag.Tax = totalPrice * 0.08m; // 8% tax rate
            ViewBag.FinalTotal = totalPrice * 1.08m; // Price + tax

            return View(cartViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder(Order order)
        {
            var username = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = GetCart();
            if (cart.IsEmpty)
            {
                return RedirectToAction(nameof(Index));
            }

            decimal totalPrice = 0;
            foreach (var item in cart.Items)
            {
                var book = _bookService.GetBookById(item.BookId);
                if (book != null)
                {
                    order.Items.Add(new OrderItem
                    {
                        BookId = item.BookId,
                        Quantity = item.Quantity,
                        UnitPrice = book.Price
                    });
                    totalPrice += book.Price * item.Quantity;
                }
            }

            order.UserId = username;
            order.OrderDate = DateTime.UtcNow;
            order.Total = totalPrice * 1.08m; // Including 8% tax
            order.Status = "Pending";

            // TODO: Save order to database
            // _orderService.CreateOrder(order);

            // Clear the cart after successful order
            cart.Clear();
            SaveCart(cart);

            TempData["OrderSuccess"] = "Your order has been placed successfully!";
            return RedirectToAction(nameof(OrderConfirmation));
        }

        public IActionResult OrderConfirmation()
        {
            if (TempData["OrderSuccess"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }
    }
}
