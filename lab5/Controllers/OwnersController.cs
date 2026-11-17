using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AnimalShelter.Auth.Models;
using Microsoft.AspNetCore.Authorization;

namespace AnimalShelter.Auth.Controllers
{
    [Authorize]
    public class OwnersController : Controller
    {
        private readonly AnimalShelterContext _context;

        public OwnersController(AnimalShelterContext context)
        {
            _context = context;
        }

        // GET: Owners (Пагинация и поиск)
        public IActionResult Index(string searchString, int page = 1)
        {
            ViewData["CurrentFilter"] = searchString;

            var owners = _context.Owners.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                owners = owners.Where(o => o.FullName.Contains(searchString));
            }

            owners = owners.OrderBy(o => o.Id);

            int pageSize = 10;
            int totalItems = owners.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Берем только записи для текущей страницы
            var items = owners.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // Передаем данные в ViewBag
            ViewBag.PageNumber = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.HasPreviousPage = page > 1;
            ViewBag.HasNextPage = page < totalPages;
            ViewBag.SearchString = searchString;

            return View(items);
        }

        // ... (Остальные методы Details, Create, Edit, Delete оставляем без изменений) ...
        // СКОПИРУЙ ИХ СЮДА ИЗ СТАРОГО ФАЙЛА (или из шаблона)
    }
}
