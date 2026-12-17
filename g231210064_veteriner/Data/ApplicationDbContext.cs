using g231210064_veteriner.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace g231210064_veteriner.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Klinik> Klinikler { get; set; } //veritabanında Klinikler başlıklı tablo oluşturuyorum 
        public DbSet<Hizmet> Hizmetler { get; set; } 
        public DbSet<Veteriner> Veterinerler { get; set; } 
        public DbSet<VeterinerHizmet> VeterinerHizmetleri { get; set; } 
        public DbSet<Musaitlik> Musaitlikler { get; set; } 
        public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; } 
        public DbSet<AsiKaydi> AsiKayitlari { get; set; } 
        public DbSet<Randevu> Randevular { get; set; }

        //EF core kendisi tanloları oluştururken ne yapacağını bilemezse diye override ediyoruz metodu
        protected override void OnModelCreating(ModelBuilder builder) //ModelBuilder tabloları ve ilişkileri ayarlamak için EF Core un 
            //verdiği alet
        {
            base.OnModelCreating(builder);//ana sınıfın kendi sürümünü çalıştırır 
            //identitynin kullanıcı, rol vb ayarları orada eğer yazmazsak identity tabloları düzgün oşluşmaz 

            //Para alanları toplam 10 hane 2 hane kuruş 
            builder.Entity<Hizmet>().Property(h => h.Ucret).HasPrecision(10, 2);//Entity<Hizmet> kısmı hizmet tablosu hakkında ayarlar 
            //yapıyorum anlamına gelir .Property(h => h.Ucret) kısmı da onun ücret sütunu hakkında 
            //HasPrecision(10,2) de toplam 10 hane 2 hane de kuruş anlamına gelir en fazla 99.999.999,99 sayısı olabilir 
            //eğer yazmazsak EF Core hangi hassasiyette tutacağını bilemez ve bize uyarı verir 
            builder.Entity<Randevu>().Property(r => r.Ucret).HasPrecision(10, 2);

            //Randevusu olan kayıtlar silinirse geçmiş randevular da gitmesin 
            //aşağısının açıklamasını satır satır aşağı doğru yazdım tek cümle gibi oku 
            builder.Entity<Randevu>()//Randevunun 
                .HasOne(r => r.EvcilHayvan).WithMany()//bir evcil hayvanı vardır. EvcilHayvanın ise çok sayıda randevusu olabilir
                .HasForeignKey(r => r.EvcilHayvanId)//bağlantıyı EvcilHayvanId tutar 
                .OnDelete(DeleteBehavior.Restrict);//Silme olursa engelle 

            builder.Entity<Randevu>()
                .HasOne(r => r.Hizmet).WithMany()
                .HasForeignKey(r => r.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Randevu>()
                .HasOne(r => r.Veteriner).WithMany()
                .HasForeignKey(r => r.VeterinerId)
                .OnDelete(DeleteBehavior.Restrict);

            //aşı kaydını giren veteriner silinemesin kaydın kime ait olduğu korunsun 
            builder.Entity<AsiKaydi>()
            .HasOne(a => a.Veteriner).WithMany()
            .HasForeignKey(a => a.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
