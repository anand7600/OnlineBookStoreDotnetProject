using Microsoft.AspNetCore.Mvc;
using BookStoreApp.Models;
using BookStoreApp.Services; // --- NEW ---
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookStoreApp.Controllers
{
    public class HomeController : Controller
    {
        // --- NEW ---
        private readonly IBookService _bookService;

        // The service is injected via constructor
        public HomeController(IBookService bookService)
        {
            _bookService = bookService;
        }
        // --- END NEW ---

        public IActionResult Index(string search)
        {
            // Get books from the service
            var filtered = _bookService.GetAllBooks(search);

            // Session for cart ID
            HttpContext.Session.SetString("CartID", "98765");

            // Cookie for preferred genre
            if (!Request.Cookies.ContainsKey("PreferredGenre"))
                Response.Cookies.Append("PreferredGenre", "Fantasy");

            ViewBag.SearchTerm = search;
            return View(filtered);
        }

        // --- NEW ACTION ---
        public IActionResult Details(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
                return NotFound();

            return View(book);
        }
        // --- END NEW ACTION ---

        public IActionResult Welcome()
        {
            var hour = DateTime.Now.Hour;
            string img = "";
            string greeting = "";

            if (hour >= 5 && hour < 12)
            {
                greeting = "Good Morning";
                img = "/images/morning.jpg";
            }
            else if (hour >= 12 && hour < 18)
            {
                greeting = "Good Afternoon";
                img = "/images/afternoon.jpg";
            }
            else
            {
                greeting = "Good Evening";
                img = "/images/evening.jpg";
            }

            ViewBag.GreetingText = greeting;
            ViewBag.GreetingImage = img;

            return View();
        }
    }
}
