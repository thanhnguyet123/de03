using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShoppingWeb.Data;
using ShoppingWeb.Models;

namespace ShoppingWeb.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly ShoppingDbContext _context;
        public SanPhamController(ShoppingDbContext context) => _context = context;

        // 1. Danh sách
        public async Task<IActionResult> Index()
        {
            var list = await _context.SanPhams.Include(s => s.DanhMuc).ToListAsync();
            return View(list);
        }

        // 2. Chi tiết
        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();

            var sp = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .FirstOrDefaultAsync(m => m.Ma == id);

            if (sp == null) return NotFound();
            return View(sp);
        }

        // 3. Thêm mới (GET)
        public IActionResult Create()
        {
            ViewBag.DanhMucMa = new SelectList(_context.DanhMucs, "Ma", "Ten");
            return View();
        }

        // 3. Thêm mới (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPham sanPham)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.DanhMucMa = new SelectList(_context.DanhMucs, "Ma", "Ten", sanPham.DanhMucMa);
            return View(sanPham);
        }

        // 4. Sửa (GET)
        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();

            var sp = await _context.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            ViewBag.DanhMucMa = new SelectList(_context.DanhMucs, "Ma", "Ten", sp.DanhMucMa);
            return View(sp);
        }

        // 4. Sửa (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, SanPham sanPham)
        {
            if (id != sanPham.Ma) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(sanPham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.DanhMucMa = new SelectList(_context.DanhMucs, "Ma", "Ten", sanPham.DanhMucMa);
            return View(sanPham);
        }

        // 5. Xóa (GET)
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var sp = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .FirstOrDefaultAsync(m => m.Ma == id);

            if (sp == null) return NotFound();
            return View(sp);
        }

        // 5. Xóa (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var sp = await _context.SanPhams.FindAsync(id);
            if (sp != null)
            {
                _context.SanPhams.Remove(sp);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}