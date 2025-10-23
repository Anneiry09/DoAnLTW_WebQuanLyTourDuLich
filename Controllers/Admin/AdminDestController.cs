using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DoAnLTW_WebQuanLyTourDuLich.Models;

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers.Admin
{
    public class AdminDestController : Controller
    {
        private Model1 db = new Model1();

        // GET: AdminDest
        public ActionResult Index()
        {
            return View(db.Destinations.ToList());
        }

        // GET: AdminDest/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Destinations destinations = db.Destinations.Find(id);
            if (destinations == null)
            {
                return HttpNotFound();
            }
            return View(destinations);
        }

        // GET: AdminDest/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminDest/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DestinationID,Name,Description,ImageUrl")] Destinations destinations)
        {
            if (ModelState.IsValid)
            {
                db.Destinations.Add(destinations);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(destinations);
        }

        // GET: AdminDest/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Destinations destinations = db.Destinations.Find(id);
            if (destinations == null)
            {
                return HttpNotFound();
            }
            return View(destinations);
        }

        // POST: AdminDest/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DestinationID,Name,Description,ImageUrl")] Destinations destinations)
        {
            if (ModelState.IsValid)
            {
                db.Entry(destinations).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(destinations);
        }

        // GET: AdminDest/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Destinations destinations = db.Destinations.Find(id);
            if (destinations == null)
            {
                return HttpNotFound();
            }
            return View(destinations);
        }

        // POST: AdminDest/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Destinations destinations = db.Destinations.Find(id);
            db.Destinations.Remove(destinations);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
