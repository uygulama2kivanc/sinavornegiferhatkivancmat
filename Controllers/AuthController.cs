using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using sinavornegiferhatkivancmat.Data;
using sinavornegiferhatkivancmat.Models;
using System.Security.Claims;

namespace sinavornegiferhatkivancmat.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Giris()
        {
            if (User.Identity!.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Giris(string kullaniciAdi, string sifre)
        {
            var user = _context.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == kullaniciAdi && u.Sifre == sifre);

            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.KullaniciAdi),
                    new Claim(ClaimTypes.Role, user.Rol),
                    new Claim("UserId", user.Id.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "Geçersiz kullanıcı adı veya şifre.";
            return View();
        }

        [HttpGet]
        public IActionResult UyeOl()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UyeOl(Kullanici kullanici)
        {
            if (_context.Kullanicilar.Any(u => u.KullaniciAdi == kullanici.KullaniciAdi))
            {
                ViewBag.Hata = "Bu kullanıcı adı zaten alınmış.";
                return View();
            }

            if (ModelState.IsValid)
            {
                kullanici.Rol = "User"; // Yeni kayıtlar her zaman kullanıcıdır.
                _context.Kullanicilar.Add(kullanici);
                await _context.SaveChangesAsync();
                return RedirectToAction("Giris");
            }

            return View(kullanici);
        }

        [HttpPost]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Giris");
        }

        [HttpGet]
        public IActionResult ErisimEngellendi()
        {
            return View();
        }
    }
}
