using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace MISWebPortal.Controllers
{
    public class EmployeeController : Controller
    {
        // TEMPORARY IN-MEMORY LIST
        private static List<Employee> employees = new List<Employee>();
        private static int nextEmployeeId = 1;

        public class Employee
        {
            public int EmployeeID { get; set; }
            public string FullName { get; set; }
            public string Gender { get; set; }
            public DateTime DOB { get; set; }
            public int DepartmentID { get; set; }
            public string Status { get; set; } = "Active";
        }

        // Helper method to get Department Name by ID
        private string GetDepartmentName(int departmentId)
        {
            var departments = DepartmentController.GetDepartments();
            var department = departments?.FirstOrDefault(d => d.DepartmentID == departmentId);
            return department?.DepartmentName ?? "Not Assigned";
        }

        // GET: Employee
        public ActionResult Index(string searchString, string statusFilter, DateTime? fromDate, DateTime? toDate)
        {
            var filteredEmployees = employees.AsEnumerable();

            // Search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                filteredEmployees = filteredEmployees.Where(e => e.FullName.Contains(searchString));
            }

            // Status filter
            if (!string.IsNullOrEmpty(statusFilter))
            {
                filteredEmployees = filteredEmployees.Where(e => e.Status == statusFilter);
            }

            // Date range filter
            if (fromDate.HasValue)
            {
                filteredEmployees = filteredEmployees.Where(e => e.DOB >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                filteredEmployees = filteredEmployees.Where(e => e.DOB <= toDate.Value);
            }

            // Get departments for display
            var departments = DepartmentController.GetDepartments();
            ViewBag.Departments = departments;

            ViewBag.SearchString = searchString;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(filteredEmployees.ToList());
        }

        // GET: Employee/Create
        public ActionResult Create()
        {
            // Get departments for dropdown
            var departments = DepartmentController.GetDepartments();
            ViewBag.Departments = departments;

            return View();
        }

        // POST: Employee/Create - WITH VALIDATION
        [HttpPost]
        public ActionResult Create(FormCollection form)
        {
            try
            {
                // Server-side validation
                var errors = new List<string>();

                // Get form values
                string fullName = form["FullName"];
                string gender = form["Gender"];
                string dobString = form["DOB"];
                string departmentId = form["DepartmentID"];
                string status = form["Status"];

                // Name validation
                if (string.IsNullOrWhiteSpace(fullName))
                    errors.Add("Full Name is required");
                else if (fullName.Trim().Length < 2)
                    errors.Add("Full Name must be at least 2 characters");

                // Gender validation
                if (string.IsNullOrWhiteSpace(gender))
                    errors.Add("Gender is required");

                // Date validation
                if (string.IsNullOrWhiteSpace(dobString))
                    errors.Add("Date of Birth is required");
                else
                {
                    DateTime dob;
                    if (DateTime.TryParse(dobString, out dob))
                    {
                        var age = DateTime.Now.Year - dob.Year;
                        if (age < 18)
                            errors.Add("Employee must be at least 18 years old");
                        if (age > 65)
                            errors.Add("Employee cannot be older than 65 years");
                    }
                    else
                    {
                        errors.Add("Invalid Date of Birth format");
                    }
                }

                // Department validation
                if (string.IsNullOrWhiteSpace(departmentId))
                    errors.Add("Department is required");
                else if (!int.TryParse(departmentId, out int deptId))
                    errors.Add("Invalid Department selection");
                else
                {
                    // Check if department exists
                    var departments = DepartmentController.GetDepartments();
                    if (!departments.Any(d => d.DepartmentID == deptId))
                        errors.Add("Selected department does not exist");
                }

                // Status validation
                if (string.IsNullOrWhiteSpace(status))
                    errors.Add("Status is required");

                // If validation errors, return to form with errors
                if (errors.Count > 0)
                {
                    // Store errors in TempData to display on form
                    string errorMessage = "Please fix the following errors:<br>• " + string.Join("<br>• ", errors);
                    TempData["ErrorMessage"] = errorMessage;

                    // Get departments for dropdown again
                    var departments = DepartmentController.GetDepartments();
                    ViewBag.Departments = departments;

                    return View();
                }

                // If validation passed, create employee
                var employee = new Employee
                {
                    EmployeeID = nextEmployeeId++,
                    FullName = fullName.Trim(),
                    Gender = gender,
                    DOB = DateTime.Parse(dobString),
                    DepartmentID = int.Parse(departmentId),
                    Status = status
                };

                employees.Add(employee);
                TempData["SuccessMessage"] = "Employee created successfully! (Temporary Storage)";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error creating employee: " + ex.Message;

                // Get departments for dropdown again
                var departments = DepartmentController.GetDepartments();
                ViewBag.Departments = departments;

                return View();
            }
        }

        // GET: Employee/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var employee = employees.FirstOrDefault(e => e.EmployeeID == id);
            if (employee == null) return RedirectToAction("Index");

            // Get departments for dropdown
            var departments = DepartmentController.GetDepartments();
            ViewBag.Departments = departments;

            return View(employee);
        }

        // POST: Employee/Edit/5 - WITH VALIDATION
        [HttpPost]
        public ActionResult Edit(int id, FormCollection form)
        {
            try
            {
                var employee = employees.FirstOrDefault(e => e.EmployeeID == id);
                if (employee != null)
                {
                    // Server-side validation
                    var errors = new List<string>();

                    string fullName = form["FullName"];
                    string gender = form["Gender"];
                    string dobString = form["DOB"];
                    string departmentId = form["DepartmentID"];
                    string status = form["Status"];

                    // Name validation
                    if (string.IsNullOrWhiteSpace(fullName))
                        errors.Add("Full Name is required");
                    else if (fullName.Trim().Length < 2)
                        errors.Add("Full Name must be at least 2 characters");

                    // Gender validation
                    if (string.IsNullOrWhiteSpace(gender))
                        errors.Add("Gender is required");

                    // Date validation
                    if (string.IsNullOrWhiteSpace(dobString))
                        errors.Add("Date of Birth is required");
                    else
                    {
                        DateTime dob;
                        if (!DateTime.TryParse(dobString, out dob))
                            errors.Add("Invalid Date of Birth format");
                        else
                        {
                            var age = DateTime.Now.Year - dob.Year;
                            if (age < 18)
                                errors.Add("Employee must be at least 18 years old");
                            if (age > 65)
                                errors.Add("Employee cannot be older than 65 years");
                        }
                    }

                    // Department validation
                    if (string.IsNullOrWhiteSpace(departmentId) || !int.TryParse(departmentId, out int deptId))
                        errors.Add("Invalid Department selection");
                    else
                    {
                        // Check if department exists
                        var departments = DepartmentController.GetDepartments();
                        if (!departments.Any(d => d.DepartmentID == deptId))
                            errors.Add("Selected department does not exist");
                    }

                    // Status validation
                    if (string.IsNullOrWhiteSpace(status))
                        errors.Add("Status is required");

                    // If validation errors
                    if (errors.Count > 0)
                    {
                        TempData["ErrorMessage"] = "Please fix the following errors:<br>• " + string.Join("<br>• ", errors);

                        // Get departments for dropdown
                        var departments = DepartmentController.GetDepartments();
                        ViewBag.Departments = departments;

                        return View(employee);
                    }

                    // Update employee if validation passed
                    employee.FullName = fullName.Trim();
                    employee.Gender = gender;
                    employee.DOB = DateTime.Parse(dobString);
                    employee.DepartmentID = int.Parse(departmentId);
                    employee.Status = status;

                    TempData["SuccessMessage"] = "Employee updated successfully! (Temporary Storage)";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating employee: " + ex.Message;

                // Get departments for dropdown
                var departments = DepartmentController.GetDepartments();
                ViewBag.Departments = departments;

                return RedirectToAction("Edit", new { id = id });
            }
        }

        // GET: Employee/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var employee = employees.FirstOrDefault(e => e.EmployeeID == id);
            if (employee == null) return RedirectToAction("Index");

            // Get department name for display
            ViewBag.DepartmentName = GetDepartmentName(employee.DepartmentID);

            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost]
        public ActionResult DeleteConfirmed(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var employee = employees.FirstOrDefault(e => e.EmployeeID == id);
            if (employee != null)
            {
                employees.Remove(employee);
                TempData["SuccessMessage"] = "Employee deleted successfully! (Temporary Storage)";
            }

            return RedirectToAction("Index");
        }

        // GET: Employee/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var employee = employees.FirstOrDefault(e => e.EmployeeID == id);
            if (employee == null) return RedirectToAction("Index");

            // Get department name for display
            ViewBag.DepartmentName = GetDepartmentName(employee.DepartmentID);

            return View(employee);
        }
    }
}