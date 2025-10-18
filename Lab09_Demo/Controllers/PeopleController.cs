using Lab09_Demo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lab09_Demo.Controllers
{
    public class PeopleController : Controller
    {
        // GET: People
        public ActionResult Index()
{
        // La variable se llama 'list'
        List<PersonModel> people = new List<PersonModel>()
        {
            new PersonModel{ Id = 1, FirstName ="John", LastName ="Doe" }, 
            new PersonModel{ Id = 2, FirstName ="Jane", LastName ="Tio" }, 
            new PersonModel{ Id = 3, FirstName ="Mike", LastName ="Wa" } 
        };
    
        return View(people);
    }

        // GET: People/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: People/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: People/Create
        [HttpPost]
        public ActionResult Create(PersonModel collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Edit/5
        public ActionResult Edit(int id)
        {
            var model = ((List<PersonModel>)Session["People"]).
                Where(x => x.Id == id).FirstOrDefault();

            return View(model);
        }

        // POST: People/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, PersonModel collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: People/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, PersonModel collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
