using BaiTap4_65133141.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaiTap4_65133141.Controllers
{
    public class GuiEmail_65133141Controller : Controller
    {
        // GET: GuiEmail_65133141
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(MailInfo model)
        {
            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
            mail.From = new System.Net.Mail.MailAddress("tan.dd.65cntt@ntu.edu.vn");
            mail.To.Add(model.To);
            mail.Subject = model.Subject;
            mail.Body = model.Body;
            mail.IsBodyHtml = true;
            System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new System.Net.NetworkCredential("tan.dd.65cntt@ntu.edu.vn", "iudk ckyz aboj cdew");
            smtp.EnableSsl = true;
            smtp.Send(mail);
            return Content("Đã gửi email.");
        }

    }
}