using System.Net;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using MiniHttpServer.Framework.Attributes;
using MyHttpServer_ORIS.Framework;
using MyHttpServer.Framework.Results;
using SemestrovkaDD.Models;
using SemestrovkaDD.Services;
using SemestrovkaDD;
using MiniHttpServer.Framework;
using MiniHttpServer.HtmlTemplating;
using MiniHttpServer.Framework.Results;

namespace SemestrovkaDD.Controllers;

[HttpController("")]
public sealed class SiteController : BaseController
{
    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");
    private string? Token => Context?.Request?.Cookies["session"]?.Value;
    private UserAccount? Current => Sessions.Find(Token);
    private readonly IHtmlTemplateRenderer _templateRenderer = new HtmlTemplateRenderer();


    private IHttpResult Page(string title, string content)
    {
        var user = Current;
        return base.Page("layout.html", new
        {
            Title = title,
            Content = content,
            IsAuthenticated = user != null,
            IsAdmin = user?.Role == "admin",
            Username = user?.Username ?? string.Empty
        });
    }

    private string RenderFragment(string templateName, object model)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "Templates",
            templateName
        );

        if (!File.Exists(path))
        {
            path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Semestrovka_DD",
                "Templates",
                templateName
            );
        }

        if (!File.Exists(path))
        {
            path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Templates",
                templateName
            );
        }

        return _templateRenderer.RenderFromFile(path, model);
    }

    [Get("")]
    public IHttpResult Index() => Page("Подземелья и пёсики", "<section class='hero compact'><h2>Добро пожаловать!</h2><p>Справочный сайт настольной игры: знакомьтесь с персонажами, изучайте типы комнат, квесты, зелья и правила.</p><a class='btn' href='/rules'>Перейти к правилам</a></section><section class='grid-cards'><article class='parch'><h2>Персонажи</h2><p>Шесть пёсиков с разными классами и способностями.</p><a href='/heroes'>Смотреть персонажей →</a></article><article class='parch'><h2>Карты комнат</h2><p>Монстры, ловушки, сокровища и другие карты подземелья.</p><a href='/rooms'>Изучить комнаты →</a></article><article class='parch'><h2>Квесты и зелья</h2><p>Дополнительные задания и одноразовые бонусы.</p><a href='/quests'>Смотреть квесты →</a></article></section>");

    [Get("heroes")]
    public IHttpResult Heroes()
    {
        var heroes = App.Repository.GetHeroes();
        var cards = RenderFragment("hero-cards.html", new
        {
            Heroes = heroes.Select(h => new
            {
                h.Name,
                h.DogClass,
                h.AbilityDescription,
                h.AbilityCostPaws,
                h.BaseSwords,
                h.BaseBows,
                h.BaseFireballs,
                h.BaseShields
            }).ToList()
        });
        return Page("Пёсики", $"<p>Выберите персонажа и познакомьтесь с его особенностями.</p><label class='search-label'>Поиск по имени или классу<input id='hero-search' type='search' placeholder='Например, рыцарь…'></label><div id='hero-results' class='grid-cards'>{cards}</div><script src='/app.js'></script>");
    }
    [Get("rooms")]
    public IHttpResult Rooms() { var rows = App.Repository.GetRoomCards(); return Page("Карты комнат", $"<p>В базе: {rows.Count} типов карт.</p><div class='table-wrap'><table><tr><th>Название</th><th>Тип</th><th>Количество</th><th>Награда</th><th>Описание</th></tr>{string.Join("", rows.Select(x => $"<tr><td>{E(x.Name)}</td><td>{E(x.CardType)}</td><td>{x.CopiesCount}</td><td>{x.CoinsReward}</td><td>{E(x.Description)}</td></tr>"))}</table></div>"); }
    [Get("quests")]
    public IHttpResult Quests() { var rows = App.Repository.GetQuests(); return Page("Квесты", $"<div class='grid-cards'>{string.Join("", rows.Select(x => $"<article class='parch'><h2>{E(x.Title)}</h2><p>{E(x.Description)}</p><p><b>Награда:</b> {x.CoinsReward} монет</p></article>"))}</div>"); }
    [Get("potions")]
    public IHttpResult Potions() { var rows = App.Repository.GetPotions(); return Page("Зелья", $"<div class='grid-cards'>{string.Join("", rows.Select(x => $"<article class='parch'><h2>{E(x.Title)}</h2><p>{E(x.Description)}</p><p><b>Бонус:</b> {E(x.BonusSymbol)} · <b>Карт:</b> {x.CopiesCount}</p></article>"))}</div>"); }
    [Get("rules")]
    public IHttpResult Rules() { var rows = App.Repository.GetRules(); var body = rows.Count == 0 ? "<p>Разделы правил пока не добавлены. Заполните таблицу rule_sections.</p>" : string.Join("", rows.Select(x => $"<article class='parch'><h2>{E(x.Title)}</h2><div>{x.ContentHtml}</div></article>")); return Page("Правила игры", body); }

    [Get("login")]
    public IHttpResult Login() => Page("Вход", "<form class='form' method='post' action='/login'><label>Логин или e-mail<input name='login' required maxlength='120' autocomplete='username'></label><label>Пароль<input type='password' name='password' required minlength='8' autocomplete='current-password'></label><button class='btn'>Войти</button></form>");
    [Post("login")]

    //вот здесь :(
    public IHttpResult LoginPost(string? login, string? password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password)) return Page("Вход", "<p class='error'>Заполните все поля.</p><a href='/login'>Назад</a>");
        var user = App.Repository.FindUser(login); var hash = App.Repository.GetPasswordHash(login);
        if (user == null || hash == null || !Passwords.Verify(password, hash)) return Page("Вход", "<p class='error'>Неверный логин или пароль.</p><a href='/login'>Попробовать снова</a>");
        Context.Response.Headers.Add("Set-Cookie", $"session={Sessions.Create(user)}; Path=/; HttpOnly; SameSite=Lax"); return new RedirectResult(user.Role == "admin" ? "/admin" : "/");
    }
    [Get("register")]
    public IHttpResult Register() => Page("Регистрация", "<form class='form' method='post' action='/register'><label>Имя пользователя<input name='username' required minlength='3' maxlength='30' pattern='[A-Za-zА-Яа-яЁё0-9_]+'></label><label>E-mail<input type='email' name='email' required maxlength='120'></label><label>Пароль<input type='password' name='password' required minlength='8' autocomplete='new-password'></label><button class='btn'>Создать аккаунт</button></form>");
    [Post("register")]
    public IHttpResult RegisterPost(string? username, string? email, string? password)
    {
        username = (username ?? "").Trim(); email = (email ?? "").Trim();
        if (!Regex.IsMatch(username, @"^[A-Za-zА-Яа-яЁё0-9_]{3,30}$") || !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$") || password == null || password.Length < 8) return Page("Регистрация", "<p class='error'>Проверьте имя (3–30 символов), e-mail и пароль (не менее 8 символов).</p><a href='/register'>Назад</a>");
        if (App.Repository.UserExists(username, email)) return Page("Регистрация", "<p class='error'>Такое имя пользователя или e-mail уже зарегистрированы.</p><a href='/register'>Назад</a>");
        App.Repository.CreateUser(username, email, Passwords.Hash(password)); return new RedirectResult("/login");
    }
    [Get("logout")]
    public IHttpResult Logout() { Sessions.Remove(Token); Context.Response.Headers.Add("Set-Cookie", "session=; Path=/; HttpOnly; SameSite=Lax; Max-Age=0"); return new RedirectResult("/"); }
    //мяу
    [Get("admin")]
    public IHttpResult Admin() { if (Current?.Role != "admin") 
    return new RedirectResult("/login"); 
     
    var heroes = App.Repository.GetHeroes();
     return Page("Управление персонажами", $"<p>Здесь администратор может добавлять, изменять и удалять персонажей.</p><p><a class='btn' href='/admin/hero'>Добавить персонажа</a></p><div class='table-wrap'><table><tr><th>Имя</th><th>Класс</th><th>Действия</th></tr>{string.Join("", heroes.Select(h => $"<tr><td>{E(h.Name)}</td><td>{E(h.DogClass)}</td><td><a href='/admin/hero?id={h.Id}'>Изменить</a> · <form class='inline' method='post' action='/admin/delete'><input type='hidden' name='id' value='{h.Id}'><button class='link-button' onclick=\"return confirm('Удалить персонажа?')\">Удалить</button></form></td></tr>"))}</table></div>"); }
    [Get("admin/hero")]
    public IHttpResult HeroForm(int? id) { if (Current?.Role != "admin") return new RedirectResult("/login"); var h = id.HasValue ? App.Repository.GetHero(id.Value) : null; if (id.HasValue && h == null) return new RedirectResult("/admin"); return Page(id.HasValue ? "Изменить персонажа" : "Новый персонаж", $"<form class='form' method='post' action='/admin/hero-save'><input type='hidden' name='id' value='{h?.Id.ToString() ?? ""}'><label>Имя<input name='name' required maxlength='100' value='{E(h?.Name)}'></label><label>Класс<input name='dogClass' required maxlength='50' value='{E(h?.DogClass)}'></label><label>Описание способности<textarea name='description' required>{E(h?.AbilityDescription)}</textarea></label><div class='form-grid'><label>Стоимость в лапках<input type='number' name='paws' min='0' value='{h?.AbilityCostPaws ?? 0}'></label><label>Мечи<input type='number' name='swords' min='0' value='{h?.BaseSwords ?? 0}'></label><label>Луки<input type='number' name='bows' min='0' value='{h?.BaseBows ?? 0}'></label><label>Огненные шары<input type='number' name='fireballs' min='0' value='{h?.BaseFireballs ?? 0}'></label><label>Щиты<input type='number' name='shields' min='0' value='{h?.BaseShields ?? 0}'></label></div><button class='btn'>Сохранить</button><a href='/admin'>Отмена</a></form>"); }
    [Post("admin/hero-save")]
    public IHttpResult SaveHero(
    int? id,
    string? name,
    string? dogClass,
    string? description,
    int? paws,
    int? swords,
    int? bows,
    int? fireballs,
    int? shields)
    {
        if (Current?.Role != "admin")
            return new RedirectResult("/login");

        name = (name ?? "").Trim();
        dogClass = (dogClass ?? "").Trim();

        if (name.Length < 2 || name.Length > 100)
            return Page("Ошибка", "<p class='error'>Имя должно содержать от 2 до 100 символов.</p><a href='/admin/hero'>Назад</a>");

        if (dogClass.Length < 2)
            return Page("Ошибка", "<p class='error'>Укажите класс персонажа (минимум 2 символа).</p><a href='/admin/hero'>Назад</a>");

        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length < 5)
            return Page("Ошибка", "<p class='error'>Описание должно содержать минимум 5 символов.</p><a href='/admin/hero'>Назад</a>");

        var numbers = new[] { paws, swords, bows, fireballs, shields };

        if (numbers.Any(x => x.HasValue && (x.Value < 0 || x.Value > 99)))
            return Page("Ошибка", "<p class='error'>Числовые значения должны быть от 0 до 99.</p><a href='/admin/hero'>Назад</a>");

        try
        {
            App.Repository.SaveHero(
                id,
                name,
                dogClass,
                description.Trim(),
                paws ?? 0,
                swords ?? 0,
                bows ?? 0,
                fireballs ?? 0,
                shields ?? 0
            );
        }
        catch (Exception)
        {
            return Page("Ошибка", "<p class='error'>Не удалось сохранить персонажа. Возможно, такое имя уже существует.</p><a href='/admin/hero'>Назад</a>");
        }

        return new RedirectResult("/admin");
    }

    [Post("admin/delete")]
    public IHttpResult DeleteHero(int id) { 
        if (Current?.Role != "admin") 
        
        return new RedirectResult("/login");
         App.Repository.DeleteHero(id); return new RedirectResult("/admin"); }

    [Get("api/heroes")]
    public IHttpResult SearchHeroes(string? q) 
    { var rows = App.Repository.GetHeroes(q).Select(h => new { name = h.Name, dogClass = h.DogClass, description = h.AbilityDescription });
     return new JsonResult(rows); }
}
