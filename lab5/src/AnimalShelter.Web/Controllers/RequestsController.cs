using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AnimalShelter.Data.Models;
using AnimalShelter.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimalShelter.Web.Controllers
{
    [Authorize]
    public class RequestsController : Controller
    {
        private readonly AnimalShelterContext _context;
        public RequestsController(AnimalShelterContext context) { _context = context; }

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            if (searchString != null) Response.Cookies.Append("RequestFilter", searchString);
            else searchString = Request.Cookies["RequestFilter"];

            var query = _context.AdoptionRequests.Include(r => r.Animal).Include(r => r.Owner).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(r => r.Status.Contains(searchString) || r.Animal.Nickname.Contains(searchString));

            int pageSize = 10;
            int totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentFilter = searchString;
            ViewBag.PageNumber = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            
            return View(items);
        }

        // ... методы Create, Edit, Delete (остаются без изменений) ...
        [Authorize(Roles = "Admin")] public IActionResult Create() { ViewBag.Animals = _context.Animals.ToList(); ViewBag.Owners = _context.Owners.ToList(); return View(); }
        [HttpPost] [Authorize(Roles = "Admin")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdoptionRequest request) { if (ModelState.IsValid) { _context.Add(request); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); } ViewBag.Animals = _context.Animals.ToList(); ViewBag.Owners = _context.Owners.ToList(); return View(request); }
        [Authorize(Roles = "Admin")] public async Task<IActionResult> Edit(int? id) { if (id == null) return NotFound(); var request = await _context.AdoptionRequests.FindAsync(id); if (request == null) return NotFound(); ViewBag.Animals = _context.Animals.ToList(); ViewBag.Owners = _context.Owners.ToList(); return View(request); }
        [HttpPost] [Authorize(Roles = "Admin")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdoptionRequest request) { if (id != request.Id) return NotFound(); if (ModelState.IsValid) { _context.Update(request); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); } ViewBag.Animals = _context.Animals.ToList(); ViewBag.Owners = _context.Owners.ToList(); return View(request); }
        [Authorize(Roles = "Admin")] public async Task<IActionResult> Delete(int? id) { if (id == null) return NotFound(); var request = await _context.AdoptionRequests.Include(r => r.Animal).Include(r => r.Owner).FirstOrDefaultAsync(m => m.Id == id); if (request == null) return NotFound(); return View(request); }
        [HttpPost, ActionName("Delete")] [Authorize(Roles = "Admin")] [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id) { var request = await _context.AdoptionRequests.FindAsync(id); if (request != null) { _context.AdoptionRequests.Remove(request); await _context.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
    }
}
