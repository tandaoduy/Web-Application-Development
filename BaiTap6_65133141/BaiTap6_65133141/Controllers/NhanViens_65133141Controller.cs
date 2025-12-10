using BaiTap6_65133141.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace BaiTap6_65133141.Controllers
{
    public class NhanViens_65133141Controller : Controller
    {
        private QLNVEntities db = new QLNVEntities();

        // GET: NhanViens_65133141
        string LayMaNV()
        {
            var maMax = db.NhanViens.ToList().Select(n => n.MaNV).Max();
            int maNV = int.Parse(maMax.Substring(2)) + 1;
            string NV = String.Concat("000", maNV.ToString());
            return "NV" + NV.Substring(maNV.ToString().Length - 1);
        }
        public ActionResult TimKiem()
        {
            var nhanViens = db.NhanViens.Include(n => n.PhongBan);
            return View(nhanViens.ToList());
        }
        [HttpPost]
        public ActionResult TimKiem(string maNV)
        {

            //var nhanViens = db.NhanViens.SqlQuery("exec NhanVien_DS '"+maNV+"' ");
            /// var nhanViens = db.NhanViens.SqlQuery("SELECT * FROM NhanVien WHERE MaNV='" + maNV + "'");
            var nhanViens = db.NhanViens.Where(abc => abc.MaNV == maNV);
            return View(nhanViens.ToList());
        }
        [HttpGet]
        public ActionResult TimKiemNC(string maNV = "", string hoTen = "", string gioiTinh = "", string luongMin = "", string luongMax = "", string diaChi = "", string maPB = "")
        {
            string min = luongMin, max = luongMax;

            if (gioiTinh != "1" && gioiTinh != "0")
                gioiTinh = null;

            ViewBag.maNV = maNV;
            ViewBag.hoTen = hoTen;
            ViewBag.gioiTinh = gioiTinh;

            if (string.IsNullOrEmpty(luongMin))
            {
                ViewBag.luongMin = "";
                min = "0";
            }
            else
            {
                ViewBag.luongMin = luongMin;
                min = luongMin;
            }

            if (string.IsNullOrEmpty(luongMax))
            {
                max = Int32.MaxValue.ToString();
                ViewBag.luongMax = "";
            }
            else
            {
                ViewBag.luongMax = luongMax;
                max = luongMax;
            }

            ViewBag.diaChi = diaChi;
            ViewBag.MaPB = new SelectList(db.PhongBans, "MaPB", "TenPB");

            // Gọi stored procedure bằng tham số (không nối chuỗi)
            var nhanViens = db.Database.SqlQuery<NhanVien>(
                "EXEC NhanVien_TimKiem @MaNV, @HoTen, @GioiTinh, @LuongMin, @LuongMax, @DiaChi, @MaPB",
                new System.Data.SqlClient.SqlParameter("@MaNV", string.IsNullOrEmpty(maNV) ? (object)DBNull.Value : maNV),
                new System.Data.SqlClient.SqlParameter("@HoTen", string.IsNullOrEmpty(hoTen) ? (object)DBNull.Value : hoTen),
                new System.Data.SqlClient.SqlParameter("@GioiTinh", string.IsNullOrEmpty(gioiTinh) ? (object)DBNull.Value : gioiTinh),
                new System.Data.SqlClient.SqlParameter("@LuongMin", string.IsNullOrEmpty(min) ? (object)DBNull.Value : min),
                new System.Data.SqlClient.SqlParameter("@LuongMax", string.IsNullOrEmpty(max) ? (object)DBNull.Value : max),
                new System.Data.SqlClient.SqlParameter("@DiaChi", string.IsNullOrEmpty(diaChi) ? (object)DBNull.Value : diaChi),
                new System.Data.SqlClient.SqlParameter("@MaPB", string.IsNullOrEmpty(maPB) ? (object)DBNull.Value : maPB)
            ).ToList();

            // --- Bổ sung: load danh sách phòng ban 1 lần và gán PhongBan cho mỗi NhanVien ---
            var phongList = db.PhongBans.ToList();
            foreach (var nv in nhanViens)
            {
                // đảm bảo nv.MaPB có giá trị, rồi gán đối tượng PhongBan tương ứng
                nv.PhongBan = phongList.FirstOrDefault(p => p.MaPB == nv.MaPB);
            }

            if (nhanViens.Count == 0)
                ViewBag.TB = "Không có thông tin tìm kiếm.";

            return View(nhanViens);
        }


        public ActionResult Index()
        {
            var nhanViens = db.NhanViens.Include(n => n.PhongBan);
            return View(nhanViens.ToList());
        }

        // GET: NhanViens_65133141/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NhanVien nhanVien = db.NhanViens.Find(id);
            if (nhanVien == null)
            {
                return HttpNotFound();
            }
            return View(nhanVien);
        }

        // GET: NhanViens_65133141/Create
        public ActionResult Create()
        {
            ViewBag.MaNV = LayMaNV();
            ViewBag.MaPB = new SelectList(db.PhongBans, "MaPB", "TenPB");
            return View();
        }

        // POST: NhanViens_65133141/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaNV,HoNV,TenNV,GioiTinh,NgaySinh,Luong,AnhNV,DiaChi,MaPB")] NhanVien nhanVien)
        {
            //System.Web.HttpPostedFileBase Avatar;
            var imgNV = Request.Files["Avatar"];
            //Lấy thông tin từ input type=file có tên Avatar
            string postedFileName = System.IO.Path.GetFileName(imgNV.FileName);
            //Lưu hình đại diện về Server
            var path = Server.MapPath("/Images/" + postedFileName);
            imgNV.SaveAs(path);

            if (ModelState.IsValid)
            {
                nhanVien.MaNV = LayMaNV();
                nhanVien.AnhNV = postedFileName;
                db.NhanViens.Add(nhanVien);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaPB = new SelectList(db.PhongBans, "MaPB", "TenPB", nhanVien.MaPB);
            return View(nhanVien);
        }
        // GET: NhanViens_65133141/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NhanVien nhanVien = db.NhanViens.Find(id);
            if (nhanVien == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaPB = new SelectList(db.PhongBans, "MaPB", "TenPB", nhanVien.MaPB);
            return View(nhanVien);
        }

        // POST: NhanViens_65133141/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaNV,HoNV,TenNV,GioiTinh,NgaySinh,Luong,AnhNV,DiaChi,MaPB")] NhanVien nhanVien)
        {
            var imgNV = Request.Files["Avatar"];
            try
            {
                if (imgNV != null && imgNV.ContentLength > 0)
                {
                    string postedFileName = System.IO.Path.GetFileName(imgNV.FileName);
                    var path = Server.MapPath("~/Images/" + postedFileName);
                    imgNV.SaveAs(path);

                    // DÒNG QUAN TRỌNG BỊ THIẾU:
                    nhanVien.AnhNV = postedFileName;
                }
            }
            catch
            { }

            if (ModelState.IsValid)
            {
                db.Entry(nhanVien).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaPB = new SelectList(db.PhongBans, "MaPB", "TenPB", nhanVien.MaPB);
            return View(nhanVien);
        }

        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            NhanVien nhanVien = db.NhanViens.Find(id);
            if (nhanVien == null)
            {
                return HttpNotFound();
            }
            return View(nhanVien);
        }
        // POST: NhanViens_65133141/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            NhanVien nhanVien = db.NhanViens.Find(id);
            db.NhanViens.Remove(nhanVien);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        public ActionResult PrintList()
        {
            var nhanViens = db.NhanViens.Include(n => n.PhongBan).OrderBy(n => n.TenNV);
            return PartialView(nhanViens.ToList());
        }
    }
}