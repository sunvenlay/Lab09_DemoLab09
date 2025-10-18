using Lab09_Demo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lab09_Demo.Controllers
{
    public class ProductController : Controller
    {
        // Función auxiliar para obtener o crear la lista en Session
        private List<ProductModel> GetProductList()
        {
            if (Session["Products"] == null)
            {
                Session["Products"] = new List<ProductModel>()
                {
                    new ProductModel{ Id = 1, Name ="Laptop", Price ="2500", ExpirationDate = 2026 },
                    new ProductModel{ Id = 2, Name ="Mouse", Price ="80", ExpirationDate = 2028 },
                    new ProductModel{ Id = 3, Name ="Teclado", Price ="120", ExpirationDate = 2027 }
                };
            }
            return (List<ProductModel>)Session["Products"];
        }

        // GET: Product
        public ActionResult Index()
        {
            var products = GetProductList();
            return View(products);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var products = GetProductList();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public ActionResult Create(ProductModel collection)
        {
            try
            {
                var products = GetProductList();

                // Generar un nuevo ID automático
                int newId = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
                collection.Id = newId;

                products.Add(collection);
                Session["Products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = GetProductList();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel collection)
        {
            try
            {
                var products = GetProductList();
                var product = products.FirstOrDefault(p => p.Id == id);

                if (product != null)
                {
                    product.Name = collection.Name;
                    product.Price = collection.Price;
                    product.ExpirationDate = collection.ExpirationDate;
                }

                Session["Products"] = products;
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = GetProductList();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var products = GetProductList();
                var product = products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    products.Remove(product);
                }

                Session["Products"] = products;
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
