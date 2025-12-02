using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace MISWebPortal.Controllers
{
    public class DepartmentController : Controller
    {
        // TEMPORARY IN-MEMORY STORAGE
        private static List<Department> departments = new List<Department>();
        private static int nextDepartmentId = 1;

        // Department class
        public class Department
        {
            public int DepartmentID { get; set; }
            public string DepartmentName { get; set; }
            public DateTime CreatedDate { get; set; } = DateTime.Now;
            public string Status { get; set; } = "Active";
        }

        // NEW METHOD: Get departments for other controllers
        public static List<Department> GetDepartments()
        {
            return departments;
        }

        // GET: Department
        public ActionResult Index()
        {
            return View(departments.OrderBy(d => d.DepartmentName).ToList());
        }

        // GET: Department/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Department/Create
        [HttpPost]
        public ActionResult Create(FormCollection form)
        {
            try
            {
                // Validation
                var errors = new List<string>();
                string departmentName = form["DepartmentName"];

                if (string.IsNullOrWhiteSpace(departmentName))
                    errors.Add("Department Name is required");
                else if (departmentName.Trim().Length < 2)
                    errors.Add("Department Name must be at least 2 characters");
                else if (departments.Any(d => d.DepartmentName.Equals(departmentName.Trim(), StringComparison.OrdinalIgnoreCase)))
                    errors.Add("Department name already exists");

                if (errors.Count > 0)
                {
                    TempData["ErrorMessage"] = "Please fix errors:<br>• " + string.Join("<br>• ", errors);
                    return RedirectToAction("Create");
                }

                var department = new Department
                {
                    DepartmentID = nextDepartmentId++,
                    DepartmentName = departmentName.Trim()
                };

                departments.Add(department);
                TempData["SuccessMessage"] = "Department created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error creating department: " + ex.Message;
                return RedirectToAction("Create");
            }
        }

        // GET: Department/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var department = departments.FirstOrDefault(d => d.DepartmentID == id);
            if (department == null) return RedirectToAction("Index");

            return View(department);
        }

        // POST: Department/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection form)
        {
            try
            {
                var department = departments.FirstOrDefault(d => d.DepartmentID == id);
                if (department != null)
                {
                    // Validation
                    var errors = new List<string>();
                    string departmentName = form["DepartmentName"];

                    if (string.IsNullOrWhiteSpace(departmentName))
                        errors.Add("Department Name is required");
                    else if (departmentName.Trim().Length < 2)
                        errors.Add("Department Name must be at least 2 characters");
                    else if (departments.Any(d => d.DepartmentID != id && d.DepartmentName.Equals(departmentName.Trim(), StringComparison.OrdinalIgnoreCase)))
                        errors.Add("Department name already exists");

                    if (errors.Count > 0)
                    {
                        TempData["ErrorMessage"] = "Please fix errors:<br>• " + string.Join("<br>• ", errors);
                        return RedirectToAction("Edit", new { id = id });
                    }

                    department.DepartmentName = departmentName.Trim();
                    TempData["SuccessMessage"] = "Department updated successfully!";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating department: " + ex.Message;
                return RedirectToAction("Edit", new { id = id });
            }
        }

        // GET: Department/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var department = departments.FirstOrDefault(d => d.DepartmentID == id);
            if (department == null) return RedirectToAction("Index");

            return View(department);
        }

        // POST: Department/Delete/5
        [HttpPost]
        public ActionResult DeleteConfirmed(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var department = departments.FirstOrDefault(d => d.DepartmentID == id);
            if (department != null)
            {
                departments.Remove(department);
                TempData["SuccessMessage"] = "Department deleted successfully!";
            }

            return RedirectToAction("Index");
        }
    }
}