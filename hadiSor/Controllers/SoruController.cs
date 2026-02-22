using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using hadiSor.Data;
using hadiSor.Models;

namespace hadiSor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoruController : ControllerBase
    {
        private readonly HadiSorContext _context;
        public SoruController(HadiSorContext context) { _context = context; }

        // --- MEVCUT AKIŞ, SORDUKLARIM VE DUVAR METODLARI (AYNEN KORUNDU) ---
        [HttpGet("akis")]
        public async Task<IActionResult> GetAkis(string tip, int kullaniciId)
        {
            var query = _context.Sorular.Where(s => !string.IsNullOrEmpty(s.Cevap));
            if (tip == "trend")
            {
                var trendSorular = await query.Where(s => s.GizlilikDerecesi == 0).Select(s => new { s.Id, s.Icerik, s.Cevap, s.AliciId, aliciAd = _context.Kullanicilar.Where(h => h.Id == s.AliciId).Select(h => h.KullaniciAdi).FirstOrDefault(), begeniSayisi = _context.Begeniler.Count(b => b.SoruId == s.Id), yorumSayisi = _context.Yorumlar.Count(y => y.SoruId == s.Id) }).OrderByDescending(x => x.begeniSayisi + x.yorumSayisi).ThenByDescending(x => x.Id).Take(50).ToListAsync();
                return Ok(trendSorular);
            }
            else if (kullaniciId > 0)
            {
                var takipEdilenler = await _context.Takipler.Where(t => t.TakipEdenId == kullaniciId && t.IsOnayli).Select(t => t.TakipEdilenId).ToListAsync();
                var takipciler = await _context.Takipler.Where(t => t.TakipEdilenId == kullaniciId && t.IsOnayli).Select(t => t.TakipEdenId).ToListAsync();
                if (tip == "takip") query = query.Where(s => takipEdilenler.Contains(s.AliciId) && (s.GizlilikDerecesi == 0 || s.GizlilikDerecesi == 3 || s.GizlilikDerecesi == 4));
                else if (tip == "takipciler") query = query.Where(s => takipciler.Contains(s.AliciId) && (s.GizlilikDerecesi == 0 || s.GizlilikDerecesi == 2 || s.GizlilikDerecesi == 4));
                else if (tip == "mutual") { var mutualIds = takipEdilenler.Intersect(takipciler).ToList(); query = query.Where(s => mutualIds.Contains(s.AliciId)); }
            }
            else return BadRequest(new { mesaj = "Bu akış için giriş yapmalısınız!" });
            var normalSorular = await query.OrderByDescending(s => s.Id).Take(50).Select(s => new { s.Id, s.Icerik, s.Cevap, s.AliciId, aliciAd = _context.Kullanicilar.Where(h => h.Id == s.AliciId).Select(h => h.KullaniciAdi).FirstOrDefault(), begeniSayisi = _context.Begeniler.Count(b => b.SoruId == s.Id), yorumSayisi = _context.Yorumlar.Count(y => y.SoruId == s.Id) }).ToListAsync();
            return Ok(normalSorular);
        }

        [HttpGet("sorduklarim/{soranId}")]
        public async Task<IActionResult> Sorduklarim(int soranId)
        {
            return Ok(await _context.Sorular.Where(s => s.SoranId == soranId).OrderByDescending(s => s.Id).Select(s => new { s.Id, s.Icerik, s.Cevap, s.AliciId, aliciAd = _context.Kullanicilar.Where(h => h.Id == s.AliciId).Select(h => h.KullaniciAdi).FirstOrDefault() }).ToListAsync());
        }

        [HttpGet("duvar/{id}")]
        public async Task<IActionResult> GetDuvar(int id, int? bakanId)
        {
            var sorular = await _context.Sorular.Where(s => s.AliciId == id && !string.IsNullOrEmpty(s.Cevap)).OrderByDescending(s => s.Id).ToListAsync();
            bool isTci = false; bool isTed = false;
            if (bakanId.HasValue && bakanId != id) { isTci = await _context.Takipler.AnyAsync(t => t.TakipEdenId == bakanId && t.TakipEdilenId == id && t.IsOnayli); isTed = await _context.Takipler.AnyAsync(t => t.TakipEdenId == id && t.TakipEdilenId == bakanId && t.IsOnayli); }
            var filtrelenmis = new List<object>();
            foreach (var s in sorular) { bool erisim = (id == bakanId) || (s.GizlilikDerecesi == 0) || (bakanId.HasValue && ((s.GizlilikDerecesi == 2 && isTci) || (s.GizlilikDerecesi == 3 && isTed) || (s.GizlilikDerecesi == 4 && isTci && isTed))); if (erisim) { var soranUser = await _context.Kullanicilar.FindAsync(s.SoranId); filtrelenmis.Add(new { s.Id, s.Icerik, s.Cevap, s.IsAnonim, s.YorumYetkisi, s.GizlilikDerecesi, soranAd = s.IsAnonim ? "🕶️ Anonim" : (soranUser?.KullaniciAdi ?? "Kullanıcı"), hasMaviTik = !s.IsAnonim && (soranUser?.IsMaviTik ?? false), begeniSayisi = _context.Begeniler.Count(b => b.SoruId == s.Id) }); } }
            return Ok(filtrelenmis);
        }

        [HttpPost("yorum-yap")]
        public async Task<IActionResult> YorumYap([FromBody] Yorum y)
        {
            var soru = await _context.Sorular.FindAsync(y.SoruId);
            if (soru == null) return NotFound();
            if (soru.AliciId != y.YorumYapanId) { bool isTci = await _context.Takipler.AnyAsync(t => t.TakipEdenId == y.YorumYapanId && t.TakipEdilenId == soru.AliciId && t.IsOnayli); bool isTed = await _context.Takipler.AnyAsync(t => t.TakipEdenId == soru.AliciId && t.TakipEdilenId == y.YorumYapanId && t.IsOnayli); if ((soru.YorumYetkisi == 1 && !isTci) || (soru.YorumYetkisi == 2 && !isTed) || (soru.YorumYetkisi == 3 && (!isTci || !isTed))) return BadRequest(new { mesaj = "Yetkiniz yok!" }); }
            _context.Yorumlar.Add(y); await _context.SaveChangesAsync(); return Ok();
        }

        [HttpGet("yorumlar/{id}")]
        public async Task<IActionResult> GetYorumlar(int id)
        {
            var ylar = await _context.Yorumlar.Where(y => y.SoruId == id).ToListAsync();
            var liste = new List<object>();
            foreach (var y in ylar) { var user = await _context.Kullanicilar.FindAsync(y.YorumYapanId); liste.Add(new { y.Id, y.Icerik, y.IsAnonim, y.YorumYapanId, kullaniciAdi = y.IsAnonim ? "🕶️ Anonim" : (user?.KullaniciAdi ?? "Kullanıcı"), hasMaviTik = !y.IsAnonim && (user?.IsMaviTik ?? false) }); }
            return Ok(liste);
        }

        // --- 🕵️ ADMİN: MODERASYON VE TOPLU SİLME ---
        [HttpGet("admin-tum-sorular")]
        public async Task<IActionResult> GetAdminTumSorular(string token)
        {
            if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized();
            var sorular = await _context.Sorular.OrderByDescending(s => s.Id).Select(s => new { s.Id, s.Icerik, s.Cevap, s.IsAnonim, GercekSoran = _context.Kullanicilar.Where(u => u.Id == s.SoranId).Select(u => u.KullaniciAdi).FirstOrDefault(), AliciAd = _context.Kullanicilar.Where(u => u.Id == s.AliciId).Select(u => u.KullaniciAdi).FirstOrDefault(), Durum = string.IsNullOrEmpty(s.Cevap) ? "Bekliyor" : "Cevaplandı" }).ToListAsync();
            return Ok(sorular);
        }

        [HttpGet("admin-tum-yorumlar")]
        public async Task<IActionResult> GetAdminTumYorumlar(string token)
        {
            if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized();
            var yorumlar = await _context.Yorumlar.OrderByDescending(y => y.Id).Select(y => new { y.Id, y.Icerik, y.IsAnonim, GercekYorumcu = _context.Kullanicilar.Where(u => u.Id == y.YorumYapanId).Select(u => u.KullaniciAdi).FirstOrDefault() }).ToListAsync();
            return Ok(yorumlar);
        }

        [HttpPost("admin-toplu-sil")]
        public async Task<IActionResult> AdminTopluSil([FromBody] TopluSilModel model, string token)
        {
            if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized();
            if (model.Ids == null || model.Ids.Count == 0) return BadRequest();
            if (model.Tip == "soru")
            {
                foreach (var id in model.Ids) { _context.Yorumlar.RemoveRange(_context.Yorumlar.Where(y => y.SoruId == id)); _context.Begeniler.RemoveRange(_context.Begeniler.Where(b => b.SoruId == id)); var s = await _context.Sorular.FindAsync(id); if (s != null) _context.Sorular.Remove(s); }
            }
            else
            {
                var silinecekYorumlar = await _context.Yorumlar.Where(y => model.Ids.Contains(y.Id)).ToListAsync();
                _context.Yorumlar.RemoveRange(silinecekYorumlar);
            }
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("admin-icerik-sil")]
        public async Task<IActionResult> AdminIcerikSil(int id, string tip, string token)
        {
            if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized();
            if (tip == "soru") { var s = await _context.Sorular.FindAsync(id); if (s != null) { _context.Yorumlar.RemoveRange(_context.Yorumlar.Where(y => y.SoruId == id)); _context.Begeniler.RemoveRange(_context.Begeniler.Where(b => b.SoruId == id)); _context.Sorular.Remove(s); } }
            else { var y = await _context.Yorumlar.FindAsync(id); if (y != null) _context.Yorumlar.Remove(y); }
            await _context.SaveChangesAsync();
            return Ok();
        }

        // --- 🚩 YENİ: ŞİKAYET SİSTEMİ METODLARI ---
        [HttpPost("sikayet-et")]
        public async Task<IActionResult> SikayetEt([FromBody] Sikayet s) { s.Tarih = DateTime.Now; _context.Sikayetler.Add(s); await _context.SaveChangesAsync(); return Ok(); }

        [HttpGet("admin-sikayetler")]
        public async Task<IActionResult> GetAdminSikayetler(string token)
        {
            if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized();
            var liste = await _context.Sikayetler.OrderByDescending(x => x.Id).Select(x => new {
                x.Id,
                x.IcerikId,
                x.Tip,
                x.Neden,
                x.Tarih,
                SikayetEden = _context.Kullanicilar.Where(u => u.Id == x.SikayetEdenId).Select(u => u.KullaniciAdi).FirstOrDefault(),
                IcerikMetni = x.Tip == "soru" ? _context.Sorular.Where(s => s.Id == x.IcerikId).Select(s => s.Icerik).FirstOrDefault() : _context.Yorumlar.Where(y => y.Id == x.IcerikId).Select(y => y.Icerik).FirstOrDefault()
            }).ToListAsync();
            return Ok(liste);
        }

        [HttpDelete("admin-sikayet-sil/{id}")]
        public async Task<IActionResult> SikayetSil(int id, string token) { if (token != "YONETICI_OZEL_ANAHTAR_2026") return Unauthorized(); var s = await _context.Sikayetler.FindAsync(id); if (s != null) { _context.Sikayetler.Remove(s); await _context.SaveChangesAsync(); } return Ok(); }

        // --- DİĞER METODLAR (KORUNDU) ---
        [HttpDelete("yorum-sil/{id}")] public async Task<IActionResult> YorumSil(int id) { var y = await _context.Yorumlar.FindAsync(id); if (y != null) { _context.Yorumlar.Remove(y); await _context.SaveChangesAsync(); } return Ok(); }
        [HttpDelete("tum-yorumlar-sil/{id}")] public async Task<IActionResult> TumYorumlarSil(int id) { var ylar = await _context.Yorumlar.Where(y => y.SoruId == id).ToListAsync(); _context.Yorumlar.RemoveRange(ylar); await _context.SaveChangesAsync(); return Ok(); }
        [HttpDelete("sil/{id}")] public async Task<IActionResult> SoruSil(int id) { var s = await _context.Sorular.FindAsync(id); if (s == null) return NotFound(); _context.Yorumlar.RemoveRange(_context.Yorumlar.Where(y => y.SoruId == id)); _context.Begeniler.RemoveRange(_context.Begeniler.Where(b => b.SoruId == id)); _context.Sorular.Remove(s); await _context.SaveChangesAsync(); return Ok(); }
        [HttpPost("sor")] public async Task<IActionResult> SoruSor([FromBody] Soru s) { _context.Sorular.Add(s); await _context.SaveChangesAsync(); return Ok(); }
        [HttpPost("cevapla")] public async Task<IActionResult> Cevapla([FromBody] Soru v) { var s = await _context.Sorular.FindAsync(v.Id); if (s == null) return NotFound(); if (!string.IsNullOrEmpty(v.Cevap)) s.Cevap = v.Cevap; s.GizlilikDerecesi = v.GizlilikDerecesi; s.YorumYetkisi = v.YorumYetkisi; await _context.SaveChangesAsync(); return Ok(); }
        [HttpPost("begeni-yap")] public async Task<IActionResult> Begeni([FromBody] Begeni b) { var m = await _context.Begeniler.FirstOrDefaultAsync(x => x.SoruId == b.SoruId && x.KullaniciId == b.KullaniciId); if (m != null) _context.Begeniler.Remove(m); else _context.Begeniler.Add(b); await _context.SaveChangesAsync(); return Ok(); }
        [HttpGet("bildirim-sayisi/{id}")] public async Task<IActionResult> GetBildirimSayisi(int id) => Ok(new { adet = await _context.Bildirimler.CountAsync(b => b.KullaniciId == id && !b.OkunduMu) });
        [HttpGet("bekleyen/{id}")] public async Task<IActionResult> GetBekleyen(int id) => Ok(await _context.Sorular.Where(s => s.AliciId == id && string.IsNullOrEmpty(s.Cevap)).OrderByDescending(s => s.Id).ToListAsync());
        [HttpPost("bildirimleri-oku/{id}")] public async Task<IActionResult> BildirimleriOku(int id) { var b = await _context.Bildirimler.Where(x => x.KullaniciId == id && !x.OkunduMu).ToListAsync(); b.ForEach(x => x.OkunduMu = true); await _context.SaveChangesAsync(); return Ok(); }
        [HttpGet("yorum-begeni-sayi/{id}")] public async Task<IActionResult> GetYBegeniSayi(int id) => Ok(new { adet = _context.YorumBegenileri.Count(x => x.YorumId == id) });
        [HttpGet("yorum-begenmeme-sayi/{id}")] public async Task<IActionResult> GetYBegenmemeSayi(int id) => Ok(new { adet = _context.YorumBegenmemeler.Count(x => x.YorumId == id) });
        [HttpPost("yorum-begeni-yap")] public async Task<IActionResult> YBegeni([FromBody] YorumBegeni b) { var m = await _context.YorumBegenileri.FirstOrDefaultAsync(x => x.YorumId == b.YorumId && x.KullaniciId == b.KullaniciId); if (m != null) _context.YorumBegenileri.Remove(m); else _context.YorumBegenileri.Add(b); await _context.SaveChangesAsync(); return Ok(); }
        [HttpPost("yorum-begenmeme-yap")] public async Task<IActionResult> YBegenmeme([FromBody] YorumBegenmeme v) { var m = await _context.YorumBegenmemeler.FirstOrDefaultAsync(x => x.YorumId == v.YorumId && x.KullaniciId == v.KullaniciId); if (m != null) _context.YorumBegenmemeler.Remove(m); else _context.YorumBegenmemeler.Add(v); await _context.SaveChangesAsync(); return Ok(); }
    }
    public class TopluSilModel { public List<int> Ids { get; set; } = new(); public string Tip { get; set; } = ""; }
}