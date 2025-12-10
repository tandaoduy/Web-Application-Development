using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ThiGK65CNTT2_65133141.Models;

namespace ThiGK65CNTT2_65133141.Controllers
{
    public class CongNhans_65133141Controller : Controller
    {
        private ThiGK65CNTT2_65133141Entities db = new ThiGK65CNTT2_65133141Entities();

        // GET: CongNhans_65133141
        public ActionResult Index()
        {
            var congNhans = db.CongNhans.Include(c => c.ToQuanLy);
            return View(congNhans.ToList());
        }

        // GET: CongNhans_65133141/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CongNhan congNhan = db.CongNhans.Find(id);
            if (congNhan == null)
            {
                return HttpNotFound();
            }
            return View(congNhan);
        }

        // GET: CongNhans_65133141/Create
        public ActionResult Create()
        {
            ViewBag.MaTo = new SelectList(db.ToQuanLies, "MaTo", "TenTo");
            return View();
        }

        // POST: CongNhans_65133141/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaCN,HoCN,TenCN,AnhDaiDien,NgaySinh,GioiTinh,SoDT,DiaChi,MaTo")] CongNhan congNhan, HttpPostedFileBase Avatar)
        {
            // bắt lỗi nếu không chọn tổ
            if (string.IsNullOrEmpty(congNhan.MaTo))
            {
                ModelState.AddModelError("MaTo", "Vui lòng chọn tổ giám sát.");
            }

            // Kiểm tra file upload
            if (Avatar == null || Avatar.ContentLength == 0)
            {
                // nếu ảnh là bắt buộc thì bật lỗi, nếu không thì comment dòng dưới
                // ModelState.AddModelError("AnhDaiDien", "Vui lòng chọn ảnh đại diện.");
            }
            else
            {
                // validate định dạng/ kích thước
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var ext = Path.GetExtension(Avatar.FileName)?.ToLower();
                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError("AnhDaiDien", "Chỉ cho phép ảnh .jpg/.png/.gif");
                }
                if (Avatar.ContentLength > 5 * 1024 * 1024) // 5MB
                {
                    ModelState.AddModelError("AnhDaiDien", "Kích thước ảnh tối đa 5MB");
                }
            }

            if (ModelState.IsValid)
            {
                if (Avatar != null && Avatar.ContentLength > 0)
                {
                    var uploads = Server.MapPath("~/Content/Images/");
                    Directory.CreateDirectory(uploads);
                    var unique = Guid.NewGuid().ToString("N") + Path.GetExtension(Avatar.FileName);
                    var savePath = Path.Combine(uploads, unique);
                    Avatar.SaveAs(savePath);
                    congNhan.AnhDaiDien = "/Content/Images/" + unique;
                }

                db.CongNhans.Add(congNhan);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaTo = new SelectList(db.ToQuanLies, "MaTo", "TenTo", congNhan.MaTo);
            return View(congNhan);
        }

        // GET: CongNhans_65133141/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CongNhan congNhan = db.CongNhans.Find(id);
            if (congNhan == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaTo = new SelectList(db.ToQuanLies, "MaTo", "TenTo", congNhan.MaTo);
            return View(congNhan);
        }

        // POST: CongNhans_65133141/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaCN,HoCN,TenCN,AnhDaiDien,NgaySinh,GioiTinh,SoDT,DiaChi,MaTo")] CongNhan congNhan)
        {
            if (ModelState.IsValid)
            {
                db.Entry(congNhan).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaTo = new SelectList(db.ToQuanLies, "MaTo", "TenTo", congNhan.MaTo);
            return View(congNhan);
        }

        // GET: CongNhans_65133141/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CongNhan congNhan = db.CongNhans.Find(id);
            if (congNhan == null)
            {
                return HttpNotFound();
            }
            return View(congNhan);
        }

        // POST: CongNhans_65133141/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            CongNhan congNhan = db.CongNhans.Find(id);
            db.CongNhans.Remove(congNhan);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult TimKiem_65133141(string maCN, string hoTen)
        {
            var q = db.CongNhans.AsQueryable();

            if (!string.IsNullOrWhiteSpace(maCN))
            {
                q = q.Where(c => c.MaCN == maCN);
            }

            if (!string.IsNullOrWhiteSpace(hoTen))
            {
                var ht = hoTen.Trim();
                q = q.Where(c => (c.HoCN + " " + c.TenCN).Contains(ht)
                                 || c.HoCN.Contains(ht)
                                 || c.TenCN.Contains(ht));
            }

            ViewBag.MaTo = new SelectList(db.ToQuanLies.ToList(), "MaTo", "TenTo");
            return View(q.ToList());
        }

        [HttpGet]
        public ActionResult TimKiemCN_65133141(string maCN = "", string hoTen = "", string gioiTinh = "", string diaChi = "", string maTo = "")
        {
            // Đảm bảo View có thể hiển thị lại các giá trị đã nhập
            ViewBag.hoTen = hoTen;
            ViewBag.MaTo = new SelectList(db.ToQuanLies.ToList(), "MaTo", "TenTo", maTo);

            // Bắt đầu truy vấn
            var q = db.CongNhans.Include(c => c.ToQuanLy).AsQueryable();

            // 1. Lọc theo Họ và Tên
            if (!string.IsNullOrWhiteSpace(hoTen))
            {
                var ht = hoTen.Trim();
                q = q.Where(c => (c.HoCN + " " + c.TenCN).Contains(ht)
                                 || c.HoCN.Contains(ht)
                                 || c.TenCN.Contains(ht));
            }

            // 2. Lọc theo Mã Tổ
            // Chú ý: trong View đã có placeholder "Tất cả". Nếu View gửi lên giá trị rỗng hoặc null, 
            // nó sẽ không lọc. Nếu View gửi lên "Tất cả" (nếu có cấu hình), bạn cần xử lý.
            // Dựa trên View bạn cung cấp, chỉ cần kiểm tra nếu MaTo có giá trị thì lọc.
            if (!string.IsNullOrWhiteSpace(maTo) && maTo != "Tất cả")
            {
                q = q.Where(c => c.MaTo == maTo);
            }

            // Xóa logic tìm kiếm theo maCN, gioiTinh, diaChi nếu View TimKiemCN không dùng chúng
            // (Nếu cần dùng, bạn hãy đưa các tham số đó vào đây)

            var ketQua = q.ToList();
            if (!ketQua.Any())
                ViewBag.ThongBao = "Không có thông tin tìm kiếm.";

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