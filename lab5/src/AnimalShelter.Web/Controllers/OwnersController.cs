using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AnimalShelter.Data.Models;
using AnimalShelter.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimalShelter.Web.Controllers
{
    [Authorize]
    public class OwnersController : Controller
    {
        private readonly AnimalShelterContext _context;
        public OwnersController(AnimalShelterContext context) { _context = context; }

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            if (searchString != null) Response.Cookies.Append("OwnerFilter", searchString);
            else searchString = Request.Cookies["OwnerFilter"];

            var query = _context.Owners.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(o => o.FullName.Contains(searchString) || o.Phone.Contains(searchString));

            int pageSize = 10;
            int totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentFilter = searchString;
            ViewBag.PageNumber = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            
            return View(items);
        }

        // ... методы Create, Edit, Delete (остаются без изменений) ...
        [Authorize(Roles = "Admin")] public IActionResult Create() => View();
        [HttpPost] [Authorize(Roles = "Admin")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Owner owner) { if (ModelState.IsValid) { _context.Add(owner); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); } return View(owner); }
        [Authorize(Roles = "Admin")] public async Task<IActionResult> Edit(int? id) { if (id == null) return NotFound(); var owner = await _context.Owners.FindAsync(id); if (owner == null) return NotFound(); return View(owner); }
        [HttpPost] [Authorize(Roles = "Admin")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Owner owner) { if (id != owner.Id) return NotFound(); if (ModelState.IsValid) { _context.Update(owner); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); } return View(owner); }
        [Authorize(Roles = "Admin")] public async Task<IActionResult> Delete(int? id) { if (id == null) return NotFound(); var owner = await _context.Owners.FirstOrDefaultAsync(m => m.Id == id); if (owner == null) return NotFound(); return View(owner); }
        [HttpPost, ActionName("Delete")] [Authorize(Roles = "Admin")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id) { var owner = await _context.Owners.FindAsync(id); if (owner != null) { _context.Owners.Remove(owner); await _context.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
    }
}
