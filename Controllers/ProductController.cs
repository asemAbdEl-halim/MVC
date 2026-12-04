using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers
{
    [Route("Prod")]
    public class ProductController : Controller
    {
        #region Actions
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var Products = new List<Product>()
            {
                new() {Id = 1 , Name = "IPhone 17"},
                new() {Id = 2 , Name = "IPhone 18"}
            };
            return Json(Products);
        }

        public IActionResult GetProductById(int id)
        {

            if (id < 0)
                return BadRequest();
            else if (id == 0)
                return RedirectToAction(nameof(Index));
            else if (id < 10)
                return NotFound();
            else
                return Json(new Product() { Id = id });
        }
        #endregion

        #region Routing

        [HttpGet]
        public IActionResult JsonAction()
        {
            return Json("Hello from Json Action");
        }
        #endregion

        [HttpGet]
        public IActionResult Search(int id , string name)
        {
            return View();
        }
    }
}
