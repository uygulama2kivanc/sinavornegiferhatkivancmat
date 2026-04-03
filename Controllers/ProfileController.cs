using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sinavornegiferhatkivancmat.Data;
using sinavornegiferhatkivancmat.Models;
using System.Security.Claims;

namespace sinavornegiferhatkivancmat.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public ProfileController(AppDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue("UserId")!);
            var profil = await _context.Profiller.FirstOrDefaultAsync(p => p.KullaniciId == userId);

            if (profil == null)
            {
                profil = new Profil { KullaniciId = userId };
            }

            return View(profil);
        }

        [HttpPost]
        public async Task<IActionResult> Index(Profil model, IFormFile? profilFoto)
        {
            var userId = int.Parse(User.FindFirstValue("UserId")!);
            var existingProfile = await _context.Profiller.FirstOrDefaultAsync(p => p.KullaniciId == userId);

            if (profilFoto != null && profilFoto.Length > 0)
            {
                string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(profilFoto.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await profilFoto.CopyToAsync(fileStream);
                }

                model.FotografYolu = "/uploads/" + uniqueFileName;
            }
            else if (existingProfile != null)
            {
                model.FotografYolu = existingProfile.FotografYolu;
            }

            if (existingProfile == null)
            {
                model.KullaniciId = userId;
                _context.Profiller.Add(model);
            }
            else
            {
                existingProfile.Ad = model.Ad;
                existingProfile.Soyad = model.Soyad;
                existingProfile.Eposta = model.Eposta;
                existingProfile.Adres = model.Adres;
                existingProfile.FotografYolu = model.FotografYolu;
                _context.Profiller.Update(existingProfile);
            }

            await _context.SaveChangesAsync();
            ViewBag.Mesaj = "Profil başarıyla güncellendi.";
            return View(model);
        }
    }
}
