using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ThiGK2025_64130660.Models;

namespace ThiGK2025_64130660.Controllers
{
    public class ThanhViens_64130660Controller : Controller
    {
        private ThiGK2025_64130660Entities db = new ThiGK2025_64130660Entities();

        // GET: ThanhViens_64130660
        public ActionResult Index()
        {
            var thanhViens = db.ThanhViens.Include(t => t.Tinh);
            return View(thanhViens.ToList());
        }

        // GET: ThanhViens_64130660/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ThanhVien thanhVien = db.ThanhViens.Find(id);
            if (thanhVien == null)
            {
                return HttpNotFound();
            }
            return View(thanhVien);
        }

        // GET: ThanhViens_64130660/Create
        public ActionResult Create()
        {
            ViewBag.MaTinh = new SelectList(db.Tinhs, "MaTinh", "TenTinh");
            return View();
        }

        // POST: ThanhViens_64130660/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaTV,HoTV,TenTV,AnhDaiDien,NgaySinh,GioiTinh,Email,DiaChi,MaTinh")] ThanhVien thanhVien, HttpPostedFileBase Avatar)
        {
            if (ModelState.IsValid)
            {
                // xử lý file upload nếu có
                if (Avatar != null && Avatar.ContentLength > 0)
                {
                    var imagesFolder = Server.MapPath("~/Content/Images");
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    var fileName = Path.GetFileName(Avatar.FileName);
                    // tạo tên file duy nhất để tránh trùng
                    var uniqueName = $"{DateTime.Now.Ticks}_{fileName}";
                    var savePath = Path.Combine(imagesFolder, uniqueName);
                    Avatar.SaveAs(savePath);

                    // lưu đường dẫn tương đối vào DB (hàm Index đã hỗ trợ cả tên file hoặc đường dẫn)
                    thanhVien.AnhDaiDien = "/Content/Images/" + uniqueName;
                }

                db.ThanhViens.Add(thanhVien);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaTinh = new SelectList(db.Tinhs, "MaTinh", "TenTinh", thanhVien.MaTinh);
            return View(thanhVien);
        }

        // POST: ThanhViens_64130660/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaTV,HoTV,TenTV,AnhDaiDien,NgaySinh,GioiTinh,Email,DiaChi,MaTinh")] ThanhVien thanhVien, HttpPostedFileBase Avatar)
        {
            if (ModelState.IsValid)
            {
                // xử lý upload ảnh mới (nếu có)
                if (Avatar != null && Avatar.ContentLength > 0)
                {
                    var imagesFolder = Server.MapPath("~/Content/Images");
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    var fileName = Path.GetFileName(Avatar.FileName);
                    var uniqueName = $"{DateTime.Now.Ticks}_{fileName}";
                    var savePath = Path.Combine(imagesFolder, uniqueName);
                    Avatar.SaveAs(savePath);

                    thanhVien.AnhDaiDien = "/Content/Images/" + uniqueName;
                }

                db.Entry(thanhVien).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaTinh = new SelectList(db.Tinhs, "MaTinh", "TenTinh", thanhVien.MaTinh);
            return View(thanhVien);
        }

        // GET: ThanhViens_64130660/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ThanhVien thanhVien = db.ThanhViens.Find(id);
            if (thanhVien == null)
            {
                return HttpNotFound();
            }
            return View(thanhVien);
        }

        // POST: ThanhViens_64130660/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            ThanhVien thanhVien = db.ThanhViens.Find(id);
            db.ThanhViens.Remove(thanhVien);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult TimKiemTV_64130660(string tenTV = "", string maTinh = "")
        {
            // 1. Chuẩn bị dữ liệu cho DropDownList (Tỉnh/Thành phố)
            // ViewBag.MaTinh sẽ được sử dụng trong View tìm kiếm (TimKiemTV_64130660.cshtml)
            ViewBag.MaTinh = new SelectList(db.Tinhs.ToList(), "MaTinh", "TenTinh", maTinh);

            // 2. Lưu lại giá trị tìm kiếm đã nhập (để hiển thị lại trên textbox)
            ViewBag.TenTV = tenTV;

            // 3. Bắt đầu truy vấn, đảm bảo Include Tinh cho WebGrid
            var q = db.ThanhViens.Include(tv => tv.Tinh).AsQueryable();

            // 4. Lọc theo Tên thành viên
            if (!string.IsNullOrWhiteSpace(tenTV))
            {
                var td = tenTV.Trim();
                // Lọc Thành viên có Họ HOẶC Tên chứa chuỗi tìm kiếm
                q = q.Where(tv => tv.HoTV.Contains(td) || tv.TenTV.Contains(td));
            }

            // 5. Lọc theo Mã Tỉnh/Thành phố (MaTinh)
            // Giả sử View sử dụng "Tất cả" hoặc giá trị rỗng cho tùy chọn không lọc
            if (!string.IsNullOrWhiteSpace(maTinh) && maTinh != "Tất cả")
            {
                // Ép kiểu nếu MaTinh trong DB là int và maTinh nhận từ form là string
                // Nếu MaTinh trong DB là string, bạn chỉ cần dùng: q = q.Where(tv => tv.MaTinh == maTinh);
                q = q.Where(tv => tv.MaTinh == maTinh);
            }

            // Tùy chọn: Bạn có thể thêm lọc theo giới tính hoặc các trường khác tại đây

            var ketQua = q.ToList();

            // 6. Kiểm tra kết quả và gửi thông báo nếu không có
            if (!ketQua.Any())
                ViewBag.ThongBao = "Không tìm thấy thành viên nào phù hợp.";

            // 7. Trả về kết quả tìm kiếm cho View TimKiemTV_64130660.cshtml
            return View(ketQua);
        }
        [HttpGet]
        public ActionResult GioiThieu_64130660()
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
