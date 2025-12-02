using System.Web.Mvc;
using System.Web.Routing;

namespace MISWebPortal
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.MapRoute(
     name: "Default",
     url: "{controller}/{action}/{id}",
     defaults: new
     {
         controller = "Employee",  // Change from "Home" to "Employee"
         action = "Index",
         id = UrlParameter.Optional
     }
 );
        }
    }
}