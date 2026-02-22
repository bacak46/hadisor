using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using hadiSor.Data;
using hadiSor.Models;

namespace hadiSor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BildirimController : ControllerBase
    {
        private readonly HadiSorContext _context;

        public BildirimController(HadiSorContext context)
        {
            _context = context;
        }

        [HttpGet("{kullaniciId}")]
        public async Task<IActionResult> GetBildirimler(int kullaniciId)
        {
            var bildirimler = await _context.Bildirimler
                .Where(b => b.KullaniciId == kullaniciId)
                .OrderByDescending(b => b.Tarih)
                .Take(10)
                .ToListAsync();
            return Ok(bildirimler);
        }

        [HttpPost("oku/{id}")]
        public async Task<IActionResult> Oku(int id)
        {
            var bildirim = await _context.Bildirimler.FindAsync(id);
            if (bildirim == null) return NotFound();
            bildirim.OkunduMu = true;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}