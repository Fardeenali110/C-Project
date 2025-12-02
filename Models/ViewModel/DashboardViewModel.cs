using System.Collections.Generic;
using System.Linq;

namespace MISWebPortal.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalEmployees { get; set; }
        public int TotalDepartments { get; set; }
        public int ActiveProjects { get; set; }
        public List<RecentActivity> RecentActivities { get; set; } = new List<RecentActivity>();

        public bool AnyRecentActivities
        {
            get { return RecentActivities != null && RecentActivities.Any(); }
        }
    }

    public class RecentActivity
    {
        public string Description { get; set; }
        public string Timestamp { get; set; }
    }
}