
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Project_tracker.Data;
using Project_tracker.Models;
using Project_tracker.ViewModels;
using Project_tracker.BusinessLogic.Email;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography; 

namespace Project_tracker.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly EmailService _emailService;

        public AccountController(
            AppDbContext context,
            IPasswordHasher<User> passwordHasher,
            EmailService emailService)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim().ToLower();

            bool emailExists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Пользователь с таким email уже существует.");

                return View(model);
            }

            var user = new User
            {
                Username = model.Username.Trim(),
                Email = email,
                Role = "Developer",
                EmailConfirmed = false,
                EmailConfirmationToken = WebEncoders.Base64UrlEncode(
                    RandomNumberGenerator.GetBytes(32)
                ),
                EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24)
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                model.Password
            );

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            string confirmationLink = Url.Action(
                "ConfirmEmail",
                "Account",
                new
                {
                    token = user.EmailConfirmationToken,
                    email = user.Email
                },
                Request.Scheme
            )!;

            try
            {
                await _emailService.SendEmailAsync(
                    user.Email,
                    "Подтверждение электронной почты",
                    $"""
                    <h2>Добро пожаловать в Project Tracker!</h2>
                    <p>Для подтверждения электронной почты перейдите по ссылке:</p>
                    <a href="{confirmationLink}">Подтвердить email</a>
                    <p>Ссылка действительна в течение 24 часов.</p>
                    """
                );

                TempData["Success"] =
                    "Регистрация прошла успешно! Проверьте почту и подтвердите email.";
            }
            catch (Exception)
            {
                TempData["Success"] =
                    "Аккаунт создан, но письмо отправить не удалось. Обратитесь к администратору.";
            }

            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model,
            string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim().ToLower();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Неверный email или пароль.");

                return View(model);
            }


            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Неверный email или пароль.");

                return View(model);
            }

            // Проверяем, подтверждена ли электронная почта
            if (!user.EmailConfirmed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Для входа необходимо подтвердить электронную почту. Проверьте свой Gmail."
                );

                return View(model);
            }

            // Создаём данные пользователя для авторизации
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(claimsIdentity);

            // Создаём авторизационную cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/ConfirmEmail
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(
            string? token,
            string? email)
        {
            // Проверяем, переданы ли необходимые данные
            if (string.IsNullOrEmpty(token) ||
                string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "Некорректная ссылка подтверждения.";
                return RedirectToAction(nameof(Login));
            }

            // Ищем пользователя по email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                TempData["Error"] = "Пользователь не найден.";
                return RedirectToAction(nameof(Login));
            }

            // Проверяем, не подтверждена ли почта ранее
            if (user.EmailConfirmed)
            {
                TempData["Success"] = "Электронная почта уже подтверждена.";
                return RedirectToAction(nameof(Login));
            }

            // Проверяем токен
            if (user.EmailConfirmationToken != token)
            {
                TempData["Error"] = "Недействительная ссылка подтверждения.";
                return RedirectToAction(nameof(Login));
            }

            // Проверяем срок действия ссылки
            if (user.EmailConfirmationTokenExpiresAt == null ||
                user.EmailConfirmationTokenExpiresAt <= DateTime.UtcNow)
            {
                TempData["Error"] = "Срок действия ссылки истёк. Необходимо запросить новое письмо.";
                return RedirectToAction(nameof(Login));
            }

            // Подтверждаем электронную почту
            user.EmailConfirmed = true;

            // Удаляем использованный токен
            user.EmailConfirmationToken = null;
            user.EmailConfirmationTokenExpiresAt = null;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Электронная почта успешно подтверждена! Теперь вы можете войти.";

            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
