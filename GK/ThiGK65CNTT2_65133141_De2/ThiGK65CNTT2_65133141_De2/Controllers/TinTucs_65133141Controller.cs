using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ThiGK65CNTT2_65133141_De2.Models;

namespace ThiGK65CNTT2_65133141_De2.Controllers
{
    public class TinTucs_65133141Controller : Controller
    {
        private Thi_65133141_De2Entities db = new Thi_65133141_De2Entities();

        // GET: TinTucs_65133141
        public ActionResult Index()
        {
            var tinTucs = db.TinTucs.Include(t => t.LoaiTinTuc);
            return View(tinTucs.ToList());
        }

        // GET: TinTucs_65133141/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TinTuc tinTuc = db.TinTucs.Find(id);
            if (tinTuc == null)
            {
                return HttpNotFound();
            }
            return View(tinTuc);
        }

        // GET: TinTucs_65133141/Create
        public ActionResult Create()
        {
            ViewBag.MaLTT = new SelectList(db.LoaiTinTucs, "MaLTT", "TenLTT");
            return View();
        }

        // POST: TinTucs_65133141/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaTT,TieuDe,NgonNgu,NguoiDang,NgayDang,AnhDaiDien,MaLTT,GhiChu")] TinTuc tinTuc, HttpPostedFileBase Avatar)
        {
            // xử lý upload file
            if (Avatar != null && Avatar.ContentLength > 0)
            {
                var uploadsFolder = Server.MapPath("~/Content/Images/TinTuc");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                var fileName = Path.GetFileName(Avatar.FileName);
                var uniqueName = Guid.NewGuid().ToString("N") + "_" + fileName;
                var fullPath = Path.Combine(uploadsFolder, uniqueName);
                Avatar.SaveAs(fullPath);
                // lưu đường dẫn tương đối để dùng Url.Content khi hiển thị
                tinTuc.AnhDaiDien = "~/Content/Images/TinTuc/" + uniqueName;
            }

            if (ModelState.IsValid)
            {
                db.TinTucs.Add(tinTuc);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaLTT = new SelectList(db.LoaiTinTucs, "MaLTT", "TenLTT", tinTuc.MaLTT);
            return View(tinTuc);
        }

        // POST: TinTucs_65133141/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TinTuc tinTuc = db.TinTucs.Find(id);
            if (tinTuc == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaLTT = new SelectList(db.LoaiTinTucs, "MaLTT", "TenLTT", tinTuc.MaLTT);
            return View(tinTuc);
        }

        // POST: TinTucs_65133141/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaTT,TieuDe,NgonNgu,NguoiDang,NgayDang,AnhDaiDien,MaLTT,GhiChu")] TinTuc tinTuc, HttpPostedFileBase Avatar)
        {
            // xử lý upload file nếu có
            if (Avatar != null && Avatar.ContentLength > 0)
            {
                var uploadsFolder = Server.MapPath("~/Content/Images/TinTuc");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                var fileName = Path.GetFileName(Avatar.FileName);
                var uniqueName = Guid.NewGuid().ToString("N") + "_" + fileName;
                var fullPath = Path.Combine(uploadsFolder, uniqueName);
                Avatar.SaveAs(fullPath);
                tinTuc.AnhDaiDien = "~/Content/Images/TinTuc/" + uniqueName;
            }

            if (ModelState.IsValid)
            {
                db.Entry(tinTuc).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaLTT = new SelectList(db.LoaiTinTucs, "MaLTT", "TenLTT", tinTuc.MaLTT);
            return View(tinTuc);
        }

        // GET: TinTucs_65133141/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TinTuc tinTuc = db.TinTucs.Find(id);
            if (tinTuc == null)
            {
                return HttpNotFound();
            }
            return View(tinTuc);
        }

        // POST: TinTucs_65133141/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            TinTuc tinTuc = db.TinTucs.Find(id);
            db.TinTucs.Remove(tinTuc);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult TimKiemTT_65133141(string tieuDe = "", string maLTT = "")
        {
            // 1. Chuẩn bị dữ liệu cho DropDownList (Loại Tin Tức)
            // ViewBag.MaLTT sẽ được sử dụng trong View tìm kiếm
            ViewBag.MaLTT = new SelectList(db.LoaiTinTucs.ToList(), "MaLTT", "TenLTT", maLTT);

            // 2. Lưu lại giá trị tìm kiếm đã nhập (để hiển thị lại trên textbox)
            ViewBag.TieuDe = tieuDe;

            // 3. Bắt đầu truy vấn, đảm bảo Include LoaiTinTuc cho WebGrid
            var q = db.TinTucs.Include(t => t.LoaiTinTuc).AsQueryable();

            // 4. Lọc theo Tiêu đề
            if (!string.IsNullOrWhiteSpace(tieuDe))
            {
                var td = tieuDe.Trim();
                // Lọc Tin tức có Tiêu đề chứa chuỗi tìm kiếm
                q = q.Where(t => t.TieuDe.Contains(td));
            }

            // 5. Lọc theo Mã Loại Tin Tức (MaLTT)
            // Giả sử View sử dụng "Tất cả" hoặc giá trị rỗng cho tùy chọn không lọc
            if (!string.IsNullOrWhiteSpace(maLTT) && maLTT != "Tất cả")
            {
                q = q.Where(t => t.MaLTT == maLTT);
            }

            // Tùy chọn: Thêm lọc theo Ngôn ngữ (nếu cần trong View tìm kiếm)
            /*
            if (ngonNgu.HasValue) // Nếu NgonNgu là kiểu bool?
            {
                 q = q.Where(t => t.NgonNgu == ngonNgu.Value);
            }
            */

            var ketQua = q.ToList();
            if (!ketQua.Any())
                ViewBag.ThongBao = "Không có thông tin tìm kiếm.";

            // 6. Trả về kết quả tìm kiếm cho View TimKiemTT_65133141.cshtml
            return View(ketQua);
        }
        [HttpGet]
        public ActionResult GioiThieu_65133141()
        {
            ViewBag.Title = "Giới thiệu";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
