using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLSV_WebApp.Models;

namespace QLSV_WebApp.Controllers
{
    public class SinhVienController : Controller
    {
        // GET: SinhVien
        private QLSVContext db = new QLSVContext();

        public ActionResult Index(string searchString)
        {
            var sinhViens = db.SinhViens.AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                sinhViens = sinhViens.Where(sv => sv.HoTen.Contains(searchString) || sv.MaSV.Contains(searchString));
            }

            ViewBag.CurrentFilter = searchString;
            return View(sinhViens.ToList());
        }


        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SinhVien sv)
        {
            if (ModelState.IsValid)
            {
                db.SinhViens.Add(sv);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sv);
        }

        public ActionResult Details(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            SinhVien sv = db.SinhViens.Find(id);
            if (sv == null) return HttpNotFound();
            return View(sv);
        }

        public ActionResult Edit(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            SinhVien sv = db.SinhViens.Find(id);
            if (sv == null) return HttpNotFound();
            return View(sv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SinhVien sv)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sv).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sv);
        }

        public ActionResult Delete(string id)
        {
            SinhVien sv = db.SinhViens.Find(id);
            if (sv == null) return HttpNotFound();
            return View(sv);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            SinhVien sv = db.SinhViens.Find(id);
            db.SinhViens.Remove(sv);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}