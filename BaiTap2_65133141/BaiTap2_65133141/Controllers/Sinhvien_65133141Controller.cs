using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;

namespace BaiTap2_65133141.Controllers
{
    public class Sinhvien_65133141Controller : Controller
    {
        // GET: Sinhvien_65133141
        public ActionResult Index1()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register1(FormCollection field)
        {
            ViewBag.Id = field["Id"];
            ViewBag.Name = field["Name"];
            ViewBag.Marks = field["Marks"];
            return View();
        }
    }
}