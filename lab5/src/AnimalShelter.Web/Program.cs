using AnimalShelter.Data;
using AnimalShelter.Data.Models;
using AnimalShelter.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Настраиваю подключение к базе данных (SQL Server)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<AnimalShelterContext>(options => options.UseSqlServer(connectionString));

// 2. Настраиваю ASP.NET Core Identity (вход/регистрация)
// Специально отключил строгие требования к паролю (чтобы можно было ставить "123456")
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => {
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
}).AddEntityFrameworkStores<AnimalShelterContext>().AddDefaultTokenProviders();

// 3. Настраиваю страницы для неавторизованных пользователей
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// 4. Подключаю контроллеры и представления (MVC)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 5. Настраиваю конвейер обработки запросов
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); // Аутентификация (вход) должна идти перед авторизацией (права)
app.UseAuthorization();

// 6. Маршрутизация по умолчанию
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 7. Блок инициализации при запуске (миграции, роли, админ, генерация данных)
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<AnimalShelterContext>();
    
    // Применяю миграции при старте (создаются таблицы, если их нет)
    db.Database.Migrate();
    
    // Создаю роли Admin и User, а также главного администратора
    await IdentityInitializer.SeedAsync(scope.ServiceProvider);

    // Если база пустая - генерирую тестовые данные (150 животных, 120 хозяев, 150 заявок)
    if (!db.Animals.Any()) {
        var random = new Random();
        
        var speciesList = new[] { "Собака", "Кошка" };
        var statuses = new[] { "Доступен", "Зарезервирован", "На лечении", "Пристроен" };
        var adjectives = new[] { "Рыжий", "Черный", "Белый", "Пушистый", "Гладкий", "Веселый", "Грустный", "Быстрый", "Сонный", "Ласковый", "Умный", "Добрый", "Смелый", "Тихий" };
        var nicknames = new[] { "Барсик", "Мурка", "Шарик", "Бобик", "Рекс", "Тузик", "Пушок", "Матильда", "Найда", "Рыжик", "Гоша", "Лео", "Соня", "Клео", "Ласка", "Джек", "Пират", "Барон", "Белка", "Стрелка" };
        
        var firstNames = new[] { "Иван", "Петр", "Сергей", "Алексей", "Дмитрий", "Андрей", "Михаил", "Николай", "Владимир", "Олег", "Анна", "Мария", "Елена", "Ольга", "Татьяна" };
        var lastNames = new[] { "Иванов", "Петров", "Смирнов", "Кузнецов", "Попов", "Соколов", "Лебедев", "Козлов", "Новиков", "Морозов", "Волков", "Зайцев", "Павлов", "Семенов", "Голубев" };
        var middleNames = new[] { "Иванович", "Петрович", "Сергеевич", "Алексеевич", "Дмитриевич", "Андреевич", "Михайлович", "Николаевич", "Владимирович", "Олегович", "Ивановна", "Петровна", "Сергеевна", "Алексеевна", "Дмитриевна" };

        // Генерирую 150 животных (кличка + прилагательное для уникальности)
        var animals = new List<Animal>();
        for (int i = 0; i < 150; i++) {
            animals.Add(new Animal {
                Nickname = $"{nicknames[random.Next(nicknames.Length)]} {adjectives[random.Next(adjectives.Length)]}",
                Species = speciesList[random.Next(speciesList.Length)],
                Status = statuses[random.Next(statuses.Length)],
                ArrivalDate = DateTime.Today.AddDays(-random.Next(1, 365))
            });
        }
        db.Animals.AddRange(animals);
        db.SaveChanges();

        // Генерирую 120 хозяев (ФИО + телефон)
        var owners = new List<Owner>();
        for (int i = 0; i < 120; i++) {
            owners.Add(new Owner {
                FullName = $"{lastNames[random.Next(lastNames.Length)]} {firstNames[random.Next(firstNames.Length)]} {middleNames[random.Next(middleNames.Length)]}",
                Phone = $"+37529{random.Next(1000000, 9999999)}"
            });
        }
        db.Owners.AddRange(owners);
        db.SaveChanges();

        // Генерирую 150 заявок (связываю случайное животное и случайного хозяина)
        var requests = new List<AdoptionRequest>();
        for (int i = 0; i < 150; i++) {
            requests.Add(new AdoptionRequest {
                AnimalId = random.Next(1, 151),
                OwnerId = random.Next(1, 121),
                RequestDate = DateTime.Today.AddDays(-random.Next(1, 100)),
                Status = random.Next(0, 2) == 0 ? "Ожидание" : "Одобрена"
            });
        }
        db.AdoptionRequests.AddRange(requests);
        db.SaveChanges();
    }
}

app.Run();
