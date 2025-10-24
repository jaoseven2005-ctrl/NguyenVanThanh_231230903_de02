using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NguyenVanThanh_231230903_de02.Models;

namespace NguyenVanThanh_231230903_de02.Controllers
{
    public class NvtCatalogsController : Controller
    {
        private readonly NvtDbContext _context;

        public NvtCatalogsController(NvtDbContext context)
        {
            _context = context;
        }

        // GET: NvtCatalogs
        public async Task<IActionResult> Index()
        {
            return View(await _context.NvtCatalog.ToListAsync());
        }

        // GET: NvtCatalogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nvtCatalog = await _context.NvtCatalog
                .FirstOrDefaultAsync(m => m.hvtId == id);
            if (nvtCatalog == null)
            {
                return NotFound();
            }

            return View(nvtCatalog);
        }

        // GET: NvtCatalogs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NvtCatalogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("hvtId,hvtCateName,hvtCatePrice,hvtCateQty,hvtPicture,hvtCateActive")] NvtCatalog nvtCatalog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nvtCatalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(nvtCatalog);
        }

        // GET: NvtCatalogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nvtCatalog = await _context.NvtCatalog.FindAsync(id);
            if (nvtCatalog == null)
            {
                return NotFound();
            }
            return View(nvtCatalog);
        }

        // POST: NvtCatalogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("hvtId,hvtCateName,hvtCatePrice,hvtCateQty,hvtPicture,hvtCateActive")] NvtCatalog nvtCatalog)
        {
            if (id != nvtCatalog.hvtId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nvtCatalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NvtCatalogExists(nvtCatalog.hvtId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nvtCatalog);
        }

        // GET: NvtCatalogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nvtCatalog = await _context.NvtCatalog
                .FirstOrDefaultAsync(m => m.hvtId == id);
            if (nvtCatalog == null)
            {
                return NotFound();
            }

            return View(nvtCatalog);
        }

        // POST: NvtCatalogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nvtCatalog = await _context.NvtCatalog.FindAsync(id);
            if (nvtCatalog != null)
            {
                _context.NvtCatalog.Remove(nvtCatalog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NvtCatalogExists(int id)
        {
            return _context.NvtCatalog.Any(e => e.hvtId == id);
        }
    }
}
