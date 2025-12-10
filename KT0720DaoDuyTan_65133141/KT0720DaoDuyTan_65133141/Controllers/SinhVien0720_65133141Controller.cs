using KT0720DaoDuyTan_65133141.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace KT0720DaoDuyTan_65133141.Controllers
{
    public class SinhVien0720_65133141Controller : Controller
    {
        private KT0720_65133141Entities db = new KT0720_65133141Entities();

        // GET: SinhVien0720_65133141
        // GET: GioiThieu_65133141
        public ActionResult GioiThieu_65133141()
        {
            return View();
        }
        public ActionResult TimKiem_65133141()
        {
            var sinhViens = db.SinhViens.Include(s => s.Lop);
            return View(sinhViens.ToList());
        }

        [HttpPost]
        public ActionResult TimKiem_65133141(string maSV, string hoTen)
        {
            var sinhViens = db.SinhViens.Where(sv => sv.MaSV == maSV);
            return View(sinhViens.ToList());
        }

        [HttpGet]
        public ActionResult TimKiemNC(string maSV = "", string hoTen = "", string gioiTinh = "", string diaChi = "", string maLop = "")
        {
            if (gioiTinh != "1" && gioiTinh != "0")
                gioiTinh = null;

            ViewBag.maSV = maSV;
            ViewBag.hoTen = hoTen;
            ViewBag.gioiTinh = gioiTinh;
            ViewBag.diaChi = diaChi;
            ViewBag.MaLop = new SelectList(db.Lops, "MaLop", "TenLop");

            var sinhViens = db.Database.SqlQuery<SinhVien>(
                "EXEC SinhVien_TimKiem @MaSV, @HoTen, @GioiTinh, @DiaChi, @MaLop",
                new System.Data.SqlClient.SqlParameter("@MaSV", string.IsNullOrEmpty(maSV) ? (object)DBNull.Value : maSV),
                new System.Data.SqlClient.SqlParameter("@HoTen", string.IsNullOrEmpty(hoTen) ? (object)DBNull.Value : hoTen),
                new System.Data.SqlClient.SqlParameter("@GioiTinh", string.IsNullOrEmpty(gioiTinh) ? (object)DBNull.Value : gioiTinh),
                new System.Data.SqlClient.SqlParameter("@DiaChi", string.IsNullOrEmpty(diaChi) ? (object)DBNull.Value : diaChi),
                new System.Data.SqlClient.SqlParameter("@MaLop", string.IsNullOrEmpty(maLop) ? (object)DBNull.Value : maLop)
            ).ToList();

            // Gán đối tượng Lớp tương ứng cho mỗi sinh viên
            var lopList = db.Lops.ToList();
            foreach (var sv in sinhViens)
            {
                sv.Lop = lopList.FirstOrDefault(l => l.MaLop == sv.MaLop);
            }

            if (sinhViens.Count == 0)
                ViewBag.TB = "Không có thông tin tìm kiếm.";

            return View(sinhViens);
        }

        public ActionResult Index()
        {
            var sinhViens = db.SinhViens.Include(s => s.Lop);
            return View(sinhViens.ToList());
        }

        // GET: SinhVien0720_65133141/Details/5
        // GET: SinhVien0720_65133141/Details/5
        public ActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                // Nếu không có id → quay lại trang Index thay vì lỗi 400
                return RedirectToAction("Index");
            }

            SinhVien sinhVien = db.SinhViens.Find(id);
            if (sinhVien == null)
            {
                // Nếu không tìm thấy sinh viên → thông báo lỗi rõ ràng
                return HttpNotFound("Không tìm thấy sinh viên có mã: " + id);
            }

            return View(sinhVien);
        }


        // GET: SinhVien0720_65133141/Create
        public ActionResult Create()
        {
            ViewBag.MaLop = new SelectList(db.Lops, "MaLop", "TenLop");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SinhVien sinhVien, HttpPostedFileBase Avatar)
        {
            if (ModelState.IsValid)
            {
                // Có upload ảnh
                if (Avatar != null && Avatar.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(Avatar.FileName);
                    string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    Avatar.SaveAs(path);
                    sinhVien.AnhSV = fileName;
                }
                else
                {
                    // ❗ Không upload ảnh → gán ảnh mặc định
                    sinhVien.AnhSV = "student.png";
                }

                db.SinhViens.Add(sinhVien);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sinhVien);
        }

        // GET: SinhVien0720_65133141/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            SinhVien sinhVien = db.SinhViens.Find(id);
            if (sinhVien == null)
                return HttpNotFound();

            ViewBag.MaLop = new SelectList(db.Lops, "MaLop", "TenLop", sinhVien.MaLop);
            return View(sinhVien);
        }

        // POST: SinhVien0720_65133141/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaSV,HoSV,TenSV,GioiTinh,NgaySinh,AnhSV,DiaChi,MaLop")] SinhVien sinhVien)
        {
            var imgSV = Request.Files["Avatar"];
            var existing = db.SinhViens.Find(sinhVien.MaSV);

            if (imgSV != null && imgSV.ContentLength > 0)
            {
                string fileName = Path.GetFileName(imgSV.FileName);
                string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                imgSV.SaveAs(path);
                sinhVien.AnhSV = fileName;
            }
            else
            {
                sinhVien.AnhSV = string.IsNullOrEmpty(existing.AnhSV) ? "student.png" : existing.AnhSV;
            }

            if (ModelState.IsValid)
            {
                db.Entry(existing).CurrentValues.SetValues(sinhVien);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaLop = new SelectList(db.Lops, "MaLop", "TenLop", sinhVien.MaLop);
            return View(sinhVien);
        }

        // GET: SinhVien0720_65133141/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            SinhVien sinhVien = db.SinhViens.Find(id);
            if (sinhVien == null)
                return HttpNotFound();

            return View(sinhVien);
        }

        // POST: SinhVien0720_65133141/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            SinhVien sinhVien = db.SinhViens.Find(id);
            db.SinhViens.Remove(sinhVien);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }

        public ActionResult PrintList()
        {
            var sinhViens = db.SinhViens.Include(s => s.Lop).OrderBy(s => s.TenSV);
            return PartialView(sinhViens.ToList());
        }

    }
}
