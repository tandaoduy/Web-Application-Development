using System.Web;
using System.Web.Mvc;

namespace KT0720DaoDuyTan_65133141
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
