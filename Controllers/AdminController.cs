using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sinavornegiferhatkivancmat.Data;
using sinavornegiferhatkivancmat.Models;

namespace sinavornegiferhatkivancmat.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var profiller = await _context.Profiller.Include(p => p.Kullanici).ToListAsync();
            return View(profiller);
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var profil = await _context.Profiller.FindAsync(id);
            if (profil == null) return NotFound();
            return View(profil);
        }

        [HttpPost]
        public async Task<IActionResult> Duzenle(Profil model)
        {
            var existingProfile = await _context.Profiller.FindAsync(model.Id);
            if (existingProfile == null) return NotFound();

            existingProfile.Ad = model.Ad;
            existingProfile.Soyad = model.Soyad;
            existingProfile.Eposta = model.Eposta;
            existingProfile.Adres = model.Adres;

            _context.Profiller.Update(existingProfile);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Sil(int id)
        {
            var profil = await _context.Profiller.Include(p => p.Kullanici).FirstOrDefaultAsync(p => p.Id == id);
            
            if (profil != null)
            {
                // Kullanıcıyı da siliyoruz
                if (profil.Kullanici != null)
                {
                    _context.Kullanicilar.Remove(profil.Kullanici);
                }
                
                _context.Profiller.Remove(profil);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
