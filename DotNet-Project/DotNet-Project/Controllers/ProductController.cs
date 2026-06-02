using DotNet_Project.Context;
using DotNet_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace DotNet_Project.Controllers
{
    public class ProductController : Controller
    {
        private readonly MyContext db;

        public ProductController(MyContext context)
        {
            db = context;
        }

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                context.Result = RedirectToAction("Login", "User");
            }
            base.OnActionExecuting(context);
        }

        private void LoadCategories()
        {
            ViewBag.Categories = db.Categories.ToList();
        }

        [HttpGet]
        public IActionResult Index()
        {
            var products = db.Products.Include(p => p.Category).ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.CategoryId == null)
                {
                    ModelState.AddModelError("CategoryId", "Please select a category.");
                    LoadCategories();
                    return View(product);
                }

                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            LoadCategories();
            return View(product);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = db.Products.Find(id);
            if (product == null)
                return NotFound();

            LoadCategories();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.CategoryId == null)
                {
                    ModelState.AddModelError("CategoryId", "Please select a category.");
                    LoadCategories();
                    return View(product);
                }

                try
                {
                    var existingProduct = db.Products.Find(product.ProductId);
                    if (existingProduct != null)
                    {
                        existingProduct.Title = product.Title;
                        existingProduct.Description = product.Description;
                        existingProduct.Price = product.Price;
                        existingProduct.Quantity = product.Quantity;
                        existingProduct.ImagePath = product.ImagePath;
                        existingProduct.CategoryId = product.CategoryId;

                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        return NotFound();
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while updating the product: " + ex.Message);
                }
            }

            LoadCategories();
            return View(product);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = db.Products.Find(id);
            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
