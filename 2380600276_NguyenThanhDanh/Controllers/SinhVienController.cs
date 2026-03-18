using _2380600276_NguyenThanhDanh.Models;
using _2380600276_NguyenThanhDanh.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace _2380600276_NguyenThanhDanh.Controllers
{
    public class SinhVienController : Controller
    {
        private readonly ISinhVienRepository _sinhVienRepo;
        private readonly INganhHocRepository _nganhHocRepo;

        public SinhVienController(ISinhVienRepository sinhVienRepo, INganhHocRepository nganhHocRepo)
        {
            _sinhVienRepo = sinhVienRepo;
            _nganhHocRepo = nganhHocRepo;
        }

        public async Task<IActionResult> Index()
        {
            var sinhViens = await _sinhVienRepo.GetAllAsync();
            return View(sinhViens);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();
            var sv = await _sinhVienRepo.GetByIdAsync(id);
            if (sv == null) return NotFound();
            return View(sv);
        }

        public async Task<IActionResult> Create()
        {
            var nganhHocs = await _nganhHocRepo.GetAllAsync();
            ViewBag.MaNganh = new SelectList(nganhHocs, "MaNganh", "TenNganh");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SinhVien sv, IFormFile Hinh)
        {
            if (ModelState.IsValid)
            {
                if (Hinh != null)
                {
                    sv.Hinh = await SaveImage(Hinh);
                }
                await _sinhVienRepo.AddAsync(sv);
                return RedirectToAction(nameof(Index));
            }

            var nganhHocs = await _nganhHocRepo.GetAllAsync();
            ViewBag.MaNganh = new SelectList(nganhHocs, "MaNganh", "TenNganh", sv.MaNganh);
            return View(sv);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            var sv = await _sinhVienRepo.GetByIdAsync(id);
            if (sv == null) return NotFound();

            var nganhHocs = await _nganhHocRepo.GetAllAsync();
            ViewBag.MaNganh = new SelectList(nganhHocs, "MaNganh", "TenNganh", sv.MaNganh);
            return View(sv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, SinhVien sv, IFormFile Hinh)
        {
            if (id != sv.MaSV) return NotFound();

            if (ModelState.IsValid)
            {
                if (Hinh != null)
                {
                    sv.Hinh = await SaveImage(Hinh);
                }
                await _sinhVienRepo.UpdateAsync(sv);
                return RedirectToAction(nameof(Index));
            }

            var nganhHocs = await _nganhHocRepo.GetAllAsync();
            ViewBag.MaNganh = new SelectList(nganhHocs, "MaNganh", "TenNganh", sv.MaNganh);
            return View(sv);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            var sv = await _sinhVienRepo.GetByIdAsync(id);
            if (sv == null) return NotFound();
            return View(sv);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _sinhVienRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImage(IFormFile image)
        {
            var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Content/images", image.FileName);
            using (var fileStream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }
            return "/Content/images/" + image.FileName;
        }
    }
}