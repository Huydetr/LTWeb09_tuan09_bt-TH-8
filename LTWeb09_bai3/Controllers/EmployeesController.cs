using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using LTWeb09_bai3.Models;
using System.IO;

namespace LTWeb09_bai3.Controllers
{
    public class EmployeesController : Controller
    {
        private QL_NhanSuEntities db = new QL_NhanSuEntities();

        // GET: Employees
        public ActionResult Index()
        {
            var tbl_Employee = db.tbl_Employee.Include(t => t.tbl_Deparment);
            return View(tbl_Employee.ToList());
        }

        // GET: Employees/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbl_Employee tbl_Employee = db.tbl_Employee.Find(id);
            if (tbl_Employee == null)
            {
                return HttpNotFound();
            }
            return View(tbl_Employee);
        }

        // GET: Employees/Create
        public ActionResult Create()
        {
            // Yêu cầu: DeptId là dropdownlist
            // Truyền danh sách phòng ban sang View qua ViewBag
            ViewBag.DeptId = new SelectList(db.tbl_Deparment, "DeptId", "Name");
            return View();
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Gender,City,DeptId")] tbl_Employee tbl_Employee, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                // Xử lý Upload file ảnh (Yêu cầu)
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    // Lấy tên file
                    var fileName = Path.GetFileName(ImageFile.FileName);
                    // Tạo đường dẫn lưu file
                    var path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    // Lưu file
                    ImageFile.SaveAs(path);

                    // Lưu tên file vào CSDL
                    tbl_Employee.Image = fileName;
                }

                db.tbl_Employee.Add(tbl_Employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Nếu model không hợp lệ, cần load lại Dropdownlist
            ViewBag.DeptId = new SelectList(db.tbl_Deparment, "DeptId", "Name", tbl_Employee.DeptId);
            return View(tbl_Employee);
        }

        // GET: Employees/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbl_Employee tbl_Employee = db.tbl_Employee.Find(id);
            if (tbl_Employee == null)
            {
                return HttpNotFound();
            }

            // Yêu cầu: DeptId là dropdownlist (và chọn đúng phòng ban hiện tại)
            ViewBag.DeptId = new SelectList(db.tbl_Deparment, "DeptId", "Name", tbl_Employee.DeptId);
            return View(tbl_Employee);
        }

        // POST: Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Gender,City,DeptId,Image")] tbl_Employee tbl_Employee, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                // Xử lý Upload file ảnh (nếu có ảnh mới)
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(ImageFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    ImageFile.SaveAs(path);
                    tbl_Employee.Image = fileName; // Cập nhật tên ảnh mới
                }
                // Nếu không có ảnh mới, thì tên ảnh cũ (đã được bind) sẽ được giữ nguyên

                db.Entry(tbl_Employee).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Nếu model không hợp lệ, cần load lại Dropdownlist
            ViewBag.DeptId = new SelectList(db.tbl_Deparment, "DeptId", "Name", tbl_Employee.DeptId);
            return View(tbl_Employee);
        }

        // GET: Employees/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tbl_Employee tbl_Employee = db.tbl_Employee.Find(id);
            if (tbl_Employee == null)
            {
                return HttpNotFound();
            }
            return View(tbl_Employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tbl_Employee tbl_Employee = db.tbl_Employee.Find(id);
            db.tbl_Employee.Remove(tbl_Employee);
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
