using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using hadiSor.Data;
using hadiSor.Models;

namespace hadiSor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HesapController : ControllerBase
    {
        private readonly HadiSorContext _context;
        public HesapController(HadiSorContext context) { _context = context; }

        private string GetClientIP()
        {
            var ip = Request.HttpContext.Connection.RemoteIpAddress?.ToString();
            return ip == "::1" ? "127.0.0.1" : ip ?? "Bilinmiyor";
        }

        // --- ADMİN GİRİŞ (MEHMET BACAK ÖZEL) ---
        [HttpPost("admin-giris")]
        public IActionResult AdminGiris([FromBody] AdminLoginModel v)
        {
            if (v.KullaniciAdi == "mehmetbacak46" && v.Sifre == "Bacak46+")
            {
                return Ok(new { mesaj = "Yönetici girişi başarılı!", adminToken = "YONETICI_OZEL_ANAHTAR_2026" });
            }
            return Unauthorized(new { mesaj = "Yönetici bilgileri hatalı!" });
        }

        // --- ADMİN RAPOR VE YÖNETİM ---
        [HttpGet("admin-rapor")]
        public async Task<IActionResult> GetAdminRapor(string token)
        {
            if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized();
            var rapor = await _context.Kullanicilar.Select(u => new { u.Id, u.KullaniciAdi, u.DogumTarihi, u.KayitIP, u.SonGirisIP, u.SonGirisTarihi, u.IsMaviTik }).OrderByDescending(u => u.SonGirisTarihi).ToListAsync();
            return Ok(rapor);
        }

        [HttpPost("mavi-tik-guncelle")]
        public async Task<IActionResult> MaviTikGuncelle(int userId, bool durum, string token)
        {
            if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized();
            var u = await _context.Kullanicilar.FindAsync(userId);
            if (u != null) { u.IsMaviTik = durum; await _context.SaveChangesAsync(); }
            return Ok();
        }

        [HttpDelete("admin-kullanici-sil")]
        public async Task<IActionResult> AdminKullaniciSil(int userId, string token)
        {
            if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized();
            var u = await _context.Kullanicilar.FindAsync(userId);
            if (u != null) { _context.Kullanicilar.Remove(u); await _context.SaveChangesAsync(); }
            return Ok();
        }

        // --- GÜVENLİ ENGELLEME METODU ---
        [HttpPost("engelle")]
        public async Task<IActionResult> Engelle([FromBody] Engel e)
        {
            var mevcut = await _context.Engeller.AnyAsync(x => x.EngelleyenId == e.EngelleyenId && x.EngellenenId == e.EngellenenId);
            if (mevcut) return Ok(new { mesaj = "Zaten engelli." });

            var t1 = await _context.Takipler.FirstOrDefaultAsync(x => x.TakipEdenId == e.EngelleyenId && x.TakipEdilenId == e.EngellenenId);
            var t2 = await _context.Takipler.FirstOrDefaultAsync(x => x.TakipEdenId == e.EngellenenId && x.TakipEdilenId == e.EngelleyenId);
            if (t1 != null) _context.Takipler.Remove(t1);
            if (t2 != null) _context.Takipler.Remove(t2);

            _context.Engeller.Add(e);
            await _context.SaveChangesAsync();
            return Ok(new { mesaj = "Engelleme mühürü basıldı!" });
        }

        [HttpPost("engeli-kaldir")]
        public async Task<IActionResult> EngeliKaldir(int engelleyenId, int engellenenId)
        {
            var e = await _context.Engeller.FirstOrDefaultAsync(x => x.EngelleyenId == engelleyenId && x.EngellenenId == engellenenId);
            if (e != null) { _context.Engeller.Remove(e); await _context.SaveChangesAsync(); }
            return Ok();
        }

        // --- PROFİL VE GİZLİLİK MANTIĞI ---
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfil(int id, int? bakanId)
        {
            var user = await _context.Kullanicilar.FindAsync(id);
            if (user == null) return NotFound();

            bool isTakip = bakanId.HasValue && await _context.Takipler.AnyAsync(x => x.TakipEdenId == bakanId && x.TakipEdilenId == id);
            bool isOnayliTakip = bakanId.HasValue && await _context.Takipler.AnyAsync(x => x.TakipEdenId == bakanId && x.TakipEdilenId == id && x.IsOnayli);
            bool isEngelli = bakanId.HasValue && await _context.Engeller.AnyAsync(x => (x.EngelleyenId == id && x.EngellenenId == bakanId) || (x.EngelleyenId == bakanId && x.EngellenenId == id));

            bool erisimVar = false;
            if (!isEngelli)
            {
                if (id == bakanId) erisimVar = true;
                else if (user.GizlilikDerecesi == 0) erisimVar = true;
                else if (user.GizlilikDerecesi == 2 && isOnayliTakip) erisimVar = true;
                else if (user.GizlilikDerecesi == 3 && await _context.Takipler.AnyAsync(x => x.TakipEdenId == id && x.TakipEdilenId == bakanId && x.IsOnayli)) erisimVar = true;
                else if (user.GizlilikDerecesi == 4 && isOnayliTakip && await _context.Takipler.AnyAsync(x => x.TakipEdenId == id && x.TakipEdilenId == bakanId && x.IsOnayli)) erisimVar = true;
            }

            return Ok(new { user.Id, user.KullaniciAdi, user.Biyografi, user.ProfilResmi, user.GizlilikDerecesi, user.IsMaviTik, takipciSayisi = await _context.Takipler.CountAsync(t => t.TakipEdilenId == id && t.IsOnayli), takipEdilenSayisi = await _context.Takipler.CountAsync(t => t.TakipEdenId == id && t.IsOnayli), erisimVar, isTakip, isOnayliTakip, isEngelli });
        }

        // --- YENİ: TAKİP İSTEĞİ YÖNETİMİ (GELENLER.HTML İÇİN) ---
        [HttpGet("bekleyen-istekler/{id}")]
        public async Task<IActionResult> GetBekleyenIstekler(int id)
        {
            var istekler = await _context.Takipler
                .Where(t => t.TakipEdilenId == id && !t.IsOnayli)
                .Join(_context.Kullanicilar, t => t.TakipEdenId, u => u.Id, (t, u) => new { t.Id, t.TakipEdenId, TakipEdenKullaniciAdi = u.KullaniciAdi, u.ProfilResmi })
                .ToListAsync();
            return Ok(istekler);
        }

        [HttpPost("takip-onayla")]
        public async Task<IActionResult> TakipOnayla([FromBody] OnayModel v)
        {
            var t = await _context.Takipler.FindAsync(v.IstekId);
            if (t == null) return NotFound();
            if (v.Onay) t.IsOnayli = true;
            else _context.Takipler.Remove(t);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // --- STANDART METODLAR ---
        [HttpGet("ara")]
        public async Task<IActionResult> KullaniciAra(string q) { if (string.IsNullOrWhiteSpace(q)) return Ok(new List<object>()); return Ok(await _context.Kullanicilar.Where(u => u.KullaniciAdi.Contains(q)).Take(10).Select(u => new { u.Id, u.KullaniciAdi, u.ProfilResmi, u.IsMaviTik }).ToListAsync()); }

        [HttpPost("giris")]
        public async Task<IActionResult> Giris([FromBody] Kullanici v) { var u = await _context.Kullanicilar.FirstOrDefaultAsync(x => x.KullaniciAdi.ToLower() == v.KullaniciAdi.ToLower() && x.Sifre == v.Sifre); if (u == null) return Unauthorized(new { mesaj = "Hatalı giriş!" }); u.SonGirisIP = GetClientIP(); u.SonGirisTarihi = DateTime.Now; await _context.SaveChangesAsync(); return Ok(new { id = u.Id, kullaniciAdi = u.KullaniciAdi }); }

        [HttpPost("kayit")]
        public async Task<IActionResult> Kayit([FromBody] Kullanici u) { if (await _context.Kullanicilar.AnyAsync(x => x.KullaniciAdi.ToLower() == u.KullaniciAdi.ToLower())) return BadRequest(new { mesaj = "Bu ad mühürlenmiş!" }); var bugun = DateTime.Today; var yas = bugun.Year - u.DogumTarihi.Year; if (u.DogumTarihi.Date > bugun.AddYears(-yas)) yas--; if (yas < 16) return BadRequest(new { mesaj = "En az 16 yaş!" }); u.KayitIP = GetClientIP(); u.SonGirisIP = u.KayitIP; u.SonGirisTarihi = DateTime.Now; _context.Kullanicilar.Add(u); await _context.SaveChangesAsync(); return Ok(new { mesaj = "Mühürlendi!" }); }

        [HttpPost("takip-et")]
        public async Task<IActionResult> TakipEt([FromBody] Takip t) { var hedef = await _context.Kullanicilar.FindAsync(t.TakipEdilenId); var mevcut = await _context.Takipler.FirstOrDefaultAsync(x => x.TakipEdenId == t.TakipEdenId && x.TakipEdilenId == t.TakipEdilenId); if (mevcut != null) _context.Takipler.Remove(mevcut); else { t.IsOnayli = (hedef?.GizlilikDerecesi == 0); _context.Takipler.Add(t); } await _context.SaveChangesAsync(); return Ok(); }

        [HttpGet("takipciler/{id}")]
        public async Task<IActionResult> GetTakipciler(int id) => Ok(await _context.Takipler.Where(t => t.TakipEdilenId == id && t.IsOnayli).Join(_context.Kullanicilar, t => t.TakipEdenId, u => u.Id, (t, u) => new { u.Id, u.KullaniciAdi, u.ProfilResmi, u.IsMaviTik }).ToListAsync());

        [HttpGet("takip-edilenler/{id}")]
        public async Task<IActionResult> GetTakipEdilenler(int id) => Ok(await _context.Takipler.Where(t => t.TakipEdenId == id && t.IsOnayli).Join(_context.Kullanicilar, t => t.TakipEdilenId, u => u.Id, (t, u) => new { u.Id, u.KullaniciAdi, u.ProfilResmi, u.IsMaviTik }).ToListAsync());

        [HttpPost("takipci-cikar")]
        public async Task<IActionResult> TakipciCikar(int benimId, int takipciId) { var t = await _context.Takipler.FirstOrDefaultAsync(x => x.TakipEdenId == takipciId && x.TakipEdilenId == benimId); if (t != null) { _context.Takipler.Remove(t); await _context.SaveChangesAsync(); } return Ok(); }

        [HttpPost("takipten-cik")]
        public async Task<IActionResult> TakiptenCik(int edenId, int edilenId) { var t = await _context.Takipler.FirstOrDefaultAsync(x => x.TakipEdenId == edenId && x.TakipEdilenId == edilenId); if (t != null) { _context.Takipler.Remove(t); await _context.SaveChangesAsync(); } return Ok(); }

        [HttpPost("guncelle")]
        public async Task<IActionResult> Guncelle([FromBody] Kullanici v) { var u = await _context.Kullanicilar.FindAsync(v.Id); if (u == null) return NotFound(); u.Biyografi = v.Biyografi; u.GizlilikDerecesi = v.GizlilikDerecesi; await _context.SaveChangesAsync(); return Ok(); }

        [HttpPost("resim-yukle")]
        public async Task<IActionResult> ResimYukle([FromForm] IFormFile file, [FromForm] int userId) { var user = await _context.Kullanicilar.FindAsync(userId); if (user == null) return NotFound(); var dosyaAdi = $"{userId}_{DateTime.Now.Ticks}{Path.GetExtension(file.FileName)}"; var yol = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", dosyaAdi); if (!Directory.Exists(Path.GetDirectoryName(yol))) Directory.CreateDirectory(Path.GetDirectoryName(yol)); using (var s = new FileStream(yol, FileMode.Create)) { await file.CopyToAsync(s); } user.ProfilResmi = "/uploads/" + dosyaAdi; await _context.SaveChangesAsync(); return Ok(new { url = user.ProfilResmi }); }

        [HttpDelete("sil/{id}")]
        public async Task<IActionResult> HesapSil(int id) { var u = await _context.Kullanicilar.FindAsync(id); if (u != null) { _context.Kullanicilar.Remove(u); await _context.SaveChangesAsync(); } return Ok(); }
    }

    // --- MODELLER ---
    public class AdminLoginModel { public string KullaniciAdi { get; set; } = ""; public string Sifre { get; set; } = ""; }
    public class OnayModel { public int IstekId { get; set; } public bool Onay { get; set; } }
}