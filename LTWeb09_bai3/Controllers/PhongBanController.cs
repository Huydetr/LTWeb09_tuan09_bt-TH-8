using LTWeb09_bai3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTWeb09_bai3.Models;

namespace LTWeb09_bai3.Controllers
{
    public class PhongBanController : Controller
    {
        private QL_NhanSuEntities db = new QL_NhanSuEntities();

        // Action này sẽ hiển thị trang có Sidebar phòng ban
        // và danh sách TOÀN BỘ nhân viên ban đầu
        public ActionResult Index()
        {
            // Lấy danh sách phòng ban cho Sidebar
            ViewBag.Departments = db.tbl_Deparment.ToList();

            // Lấy danh sách nhân viên
            var employees = db.tbl_Employee.ToList();
            return View(employees);
        }

        // Action này hiển thị danh sách nhân viên đã được lọc theo phòng ban
        // (Theo yêu cầu trong ảnh image_5cdb8d.jpg)
        public ActionResult ShowEmplParameter(int? id)
        {
            if (id == null)
            {
                // Nếu không có id, quay về trang Index
                return RedirectToAction("Index");
            }

            // Lấy danh sách nhân viên thuộc phòng ban có id tương ứng
            var employees = db.tbl_Employee.Where(e => e.DeptId == id).ToList();

            // Lấy tên phòng ban để hiển thị tiêu đề (nếu muốn)
            ViewBag.DeptName = db.tbl_Deparment.Find(id)?.Name;

            // Ghi nhớ lại DeptId để tạo link "Go Back"
            ViewBag.DeptId = id;

            return View(employees);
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