using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LabMVC.Models;

namespace LabMVC.Controllers
{
    public class ProductFinalController : Controller
    {
        List<ProductModel> products = new List<ProductModel>();
        // GET: ProductFinal
        public ActionResult Index()
        {
            if (Session["products"] == null)
            {
                products.Add(new ProductModel { Id = 1, Name = "Laptop", Price = 999.99m });
                products.Add(new ProductModel { Id = 2, Name = "Teclado", Price = 999.99m });
                products.Add(new ProductModel { Id = 3, Name = "Mouse", Price = 999.99m });

                Session["products"] = products;
            }
            
            return View(Session["products"]);
        }

        // GET: ProductFinal/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProductFinal/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductFinal/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                var productList = (List<ProductModel>)Session["products"];
                model.Id = productList.Max(p => p.Id) + 1;
                productList.Add(model);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductFinal/Edit/5
        public ActionResult Edit(int id)
        {
            var productList = (List<ProductModel>)Session["products"];
            var product = productList.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        // POST: ProductFinal/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                var productList = (List<ProductModel>)Session["products"];
                var product = productList.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    product.Name = collection["Name"];
                    product.Price = decimal.Parse(collection["Price"]);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductFinal/Delete/5
        public ActionResult Delete(int id)
        {
            var productList = (List<ProductModel>)Session["products"];
            var product = productList.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        // POST: ProductFinal/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                var productList = (List<ProductModel>)Session["products"];
                var product = productList.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    productList.Remove(product);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
