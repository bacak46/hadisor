using Microsoft.EntityFrameworkCore;
using hadiSor.Models;

namespace hadiSor.Data
{
    public class HadiSorContext : DbContext
    {
        public HadiSorContext(DbContextOptions<HadiSorContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; } = null!;
        public DbSet<Soru> Sorular { get; set; } = null!;
        public DbSet<Takip> Takipler { get; set; } = null!;
        public DbSet<Bildirim> Bildirimler { get; set; } = null!;
        public DbSet<Yorum> Yorumlar { get; set; } = null!;
        public DbSet<Begeni> Begeniler { get; set; } = null!;
        public DbSet<YorumBegeni> YorumBegenileri { get; set; } = null!;
        public DbSet<YorumBegenmeme> YorumBegenmemeler { get; set; } = null!;

        // YENİ MÜHÜR: Kişi engelleme kayıtları buraya yapılacak
        public DbSet<Engel> Engeller { get; set; } = null!;

        // 🚩 ŞİKAYET MÜHÜRÜ: Kullanıcı ihbarları bu tabloda toplanacak
        public DbSet<Sikayet> Sikayetler { get; set; } = null!;
    }
}