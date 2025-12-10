using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ThiGK2025_65133141.Models;

namespace ThiGK2025_65133141.Controllers
{
    public class GiangViens_65133141Controller : Controller
    {
        private ThiGK2025_65133141Entities db = new ThiGK2025_65133141Entities();

        // GET: GiangViens_65133141
        public ActionResult Index()
        {
            var giangViens = db.GiangViens.Include(g => g.BoMon);
            return View(giangViens.ToList());
        }

        // GET: GiangViens_65133141/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GiangVien giangVien = db.GiangViens.Find(id);
            if (giangVien == null)
            {
                return HttpNotFound();
            }
            return View(giangVien);
        }

        // GET: GiangViens_65133141/Create
        public ActionResult Create()
        {
            ViewBag.MaBM = new SelectList(db.BoMons, "MaBM", "TenBM");
            return View();
        }

        // POST: GiangViens_65133141/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaGV,HoGV,TenGV,NgaySinh,GioiTinh,Email,AnhGV,MaBM")] GiangVien giangVien, HttpPostedFileBase AnhGVFile)
        {
            if (AnhGVFile != null && AnhGVFile.ContentLength > 0)
            {
                var ext = Path.GetExtension(AnhGVFile.FileName);
                var fileName = Guid.NewGuid().ToString() + ext;
                var imagesPath = Server.MapPath("~/Content/Images");
                Directory.CreateDirectory(imagesPath);
                var fullPath = Path.Combine(imagesPath, fileName);
                AnhGVFile.SaveAs(fullPath);

                // Lưu tên file (Index.cshtml đã xử lý đường dẫn nếu chỉ là tên file)
                giangVien.AnhGV = fileName;
            }

            if (ModelState.IsValid)
            {
                db.GiangViens.Add(giangVien);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaBM = new SelectList(db.BoMons, "MaBM", "TenBM", giangVien.MaBM);
            return View(giangVien);
        }

        // GET: GiangViens_65133141/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GiangVien giangVien = db.GiangViens.Find(id);
            if (giangVien == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaBM = new SelectList(db.BoMons, "MaBM", "TenBM", giangVien.MaBM);
            return View(giangVien);
        }

        // POST: GiangViens_65133141/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaGV,HoGV,TenGV,NgaySinh,GioiTinh,Email,AnhGV,MaBM")] GiangVien giangVien, HttpPostedFileBase AnhGVFile)
        {
            // Lấy bản ghi gốc để giữ ảnh cũ nếu không upload ảnh mới
            var original = db.GiangViens.Find(giangVien.MaGV);
            if (original == null)
            {
                return HttpNotFound();
            }

            if (AnhGVFile != null && AnhGVFile.ContentLength > 0)
            {
                var ext = Path.GetExtension(AnhGVFile.FileName);
                var fileName = Guid.NewGuid().ToString() + ext;
                var imagesPath = Server.MapPath("~/Content/Images");
                Directory.CreateDirectory(imagesPath);
                var fullPath = Path.Combine(imagesPath, fileName);
                AnhGVFile.SaveAs(fullPath);

                giangVien.AnhGV = fileName;
            }
            else
            {
                // nếu không upload ảnh mới thì giữ ảnh cũ
                giangVien.AnhGV = original.AnhGV;
            }

            if (ModelState.IsValid)
            {
                db.Entry(giangVien).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaBM = new SelectList(db.BoMons, "MaBM", "TenBM", giangVien.MaBM);
            return View(giangVien);
        }

        // GET: GiangViens_65133141/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GiangVien giangVien = db.GiangViens.Find(id);
            if (giangVien == null)
            {
                return HttpNotFound();
            }
            return View(giangVien);
        }

        // POST: GiangViens_65133141/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            GiangVien giangVien = db.GiangViens.Find(id);
            db.GiangViens.Remove(giangVien);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult TimKiemGV_65133141(string tenGV = "", string maBM = "")
        {
            // 1. Chuẩn bị dữ liệu cho DropDownList (Bộ môn)
            // ViewBag.MaBM sẽ được sử dụng trong View tìm kiếm
            ViewBag.MaBM = new SelectList(db.BoMons.ToList(), "MaBM", "TenBM", maBM);

            // 2. Lưu lại giá trị tìm kiếm đã nhập (để hiển thị lại trên textbox)
            ViewBag.TenGV = tenGV;

            // 3. Bắt đầu truy vấn, đảm bảo Include BoMon
            var q = db.GiangViens.Include(gv => gv.BoMon).AsQueryable();

            // 4. Lọc theo Tên/Họ giảng viên
            if (!string.IsNullOrWhiteSpace(tenGV))
            {
                var td = tenGV.Trim();
                // Lọc Giảng viên có Họ HOẶC Tên chứa chuỗi tìm kiếm
                q = q.Where(gv => gv.HoGV.Contains(td) || gv.TenGV.Contains(td));
            }

            // 5. Lọc theo Mã Bộ môn (MaBM)
            // Giả sử View sử dụng "Tất cả" hoặc giá trị rỗng cho tùy chọn không lọc
            if (!string.IsNullOrWhiteSpace(maBM) && maBM != "Tất cả")
            {
                // Giả định MaBM là string
                q = q.Where(gv => gv.MaBM == maBM);
            }

            // Tùy chọn: Bạn có thể thêm lọc theo giới tính hoặc các trường khác tại đây

            var ketQua = q.ToList();

            // 6. Kiểm tra kết quả và gửi thông báo nếu không có
            if (!ketQua.Any())
                ViewBag.ThongBao = "Không tìm thấy giảng viên nào phù hợp.";

            // 7. Trả về kết quả tìm kiếm cho View TimKiemGV_65133141.cshtml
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
