using System.Web.Mvc;
using MISWebPortal.Models.ViewModels;

namespace MISWebPortal.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var dashboard = new DashboardViewModel
            {
                TotalEmployees = 0,
                TotalDepartments = 0,
                ActiveProjects = 0,
                RecentActivities = new System.Collections.Generic.List<RecentActivity>
                {
                    new RecentActivity {
                        Description = "Welcome to MIS Portal",
                        Timestamp = "Just now"
                    }
                }
            };
            return View(dashboard);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}