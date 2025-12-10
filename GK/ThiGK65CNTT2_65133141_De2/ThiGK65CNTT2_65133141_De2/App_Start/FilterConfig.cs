using System.Web;
using System.Web.Mvc;

namespace ThiGK65CNTT2_65133141_De2
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
