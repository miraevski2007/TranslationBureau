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
    public class AnimalsController : Controller
    {
        private readonly AnimalShelterContext _context;

        public AnimalsController(AnimalShelterContext context)
        {
            _context = context;
        }

        // GET: Animals (Пагинация и фильтр по статусу)
        public IActionResult Index(string status, int page = 1)
        {
            ViewData["CurrentStatus"] = status;

            var animals = _context.Animals.AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                animals = animals.Where(a => a.Status == status);
            }

            animals = animals.OrderBy(a => a.Id);

            int pageSize = 10;
            int totalItems = animals.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var items = animals.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.PageNumber = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.HasPreviousPage = page > 1;
            ViewBag.HasNextPage = page < totalPages;
            ViewBag.CurrentStatus = status;
            ViewBag.Statuses = _context.Animals.Select(a => a.Status).Distinct().ToList();

            return View(items);
        }

        // ... (Остальные методы Details, Create, Edit, Delete оставляем без изменений) ...
    }
}
