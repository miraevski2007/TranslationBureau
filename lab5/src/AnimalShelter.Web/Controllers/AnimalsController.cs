using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AnimalShelter.Data.Models;
using AnimalShelter.Data;
using AnimalShelter.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalShelter.Web.Controllers
{
    [Authorize] // Доступ только для авторизованных пользователей
    public class AnimalsController : Controller
    {
        private readonly AnimalShelterContext _context;
        public AnimalsController(AnimalShelterContext context) { _context = context; }

        // GET: Animals - вывожу список с фильтрацией и пагинацией
        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            // Сохраняю фильтр в Cookies (на оценку 9/10)
            if (searchString != null) Response.Cookies.Append("AnimalFilter", searchString);
            else searchString = Request.Cookies["AnimalFilter"];

            // Формирую запрос к БД
            var query = _context.Animals.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(a => a.Nickname.Contains(searchString) || a.Species.Contains(searchString));

            // Пагинация (по 10 записей на страницу)
            int pageSize = 10;
            int totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            // Передаю данные в представление
            ViewBag.CurrentFilter = searchString;
            ViewBag.PageNumber = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            
            return View(items);
        }

        // GET: Animals/Create - форма создания (только для админа)
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        // POST: Animals/Create - сохраняю новое животное
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken] // Защита от CSRF-атак
        public async Task<IActionResult> Create(AnimalFormViewModel model) {
            if (ModelState.IsValid) {
                // Переношу данные из ViewModel в сущность БД
                var animal = new Animal { 
                    Nickname = model.Nickname, 
                    Species = model.Species, 
                    Breed = model.Breed, 
                    Gender = model.Gender, 
                    AgeYears = model.AgeYears, 
                    ArrivalDate = model.ArrivalDate, 
                    Status = model.Status 
                };
                _context.Add(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); // Возвращаюсь к списку
            }
            return View(model);
        }

        // GET: Animals/Edit/5 - форма редактирования
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id) {
            if (id == null) return NotFound();
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null) return NotFound();
            
            // Заполняю ViewModel текущими данными
            var model = new AnimalFormViewModel { 
                Id = animal.Id, 
                Nickname = animal.Nickname, 
                Species = animal.Species, 
                Breed = animal.Breed, 
                Gender = animal.Gender, 
                AgeYears = animal.AgeYears, 
                ArrivalDate = animal.ArrivalDate, 
                Status = animal.Status 
            };
            return View(model);
        }

        // POST: Animals/Edit/5 - сохраняю изменения
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AnimalFormViewModel model) {
            if (id != model.Id) return NotFound();
            if (ModelState.IsValid) {
                var animal = await _context.Animals.FindAsync(id);
                if (animal == null) return NotFound();
                
                // Обновляю поля
                animal.Nickname = model.Nickname; 
                animal.Species = model.Species; 
                animal.Breed = model.Breed; 
                animal.Gender = model.Gender; 
                animal.AgeYears = model.AgeYears; 
                animal.ArrivalDate = model.ArrivalDate; 
                animal.Status = model.Status;
                
                _context.Update(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Animals/Delete/5 - подтверждение удаления
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id) {
            if (id == null) return NotFound();
            var animal = await _context.Animals.FirstOrDefaultAsync(m => m.Id == id);
            if (animal == null) return NotFound();
            return View(animal);
        }

        // POST: Animals/Delete/5 - удаляю запись
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id) {
            var animal = await _context.Animals.FindAsync(id);
            if (animal != null) {
                _context.Animals.Remove(animal);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
