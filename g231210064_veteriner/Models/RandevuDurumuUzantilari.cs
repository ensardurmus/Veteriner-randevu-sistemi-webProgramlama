namespace g231210064_veteriner.Models
{
    //randevuDurumu için ekranda kullanılacak Türkçe yazı ve bootstrap rozet rengi
    public static class RandevuDurumuUzantilari
    {
        public static string Yazi(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Bekliyor => "Bekliyor",
            RandevuDurumu.Onaylandi => "Onaylandı",
            RandevuDurumu.Reddedildi => "Reddedildi",
            RandevuDurumu.Tamamlandi => "Tamamlandı",
            _ => durum.ToString()
        };

        public static string RozetSinifi(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Bekliyor => "bg-warning text-dark",
            RandevuDurumu.Onaylandi => "bg-primary",
            RandevuDurumu.Reddedildi => "bg-danger",
            RandevuDurumu.Tamamlandi => "bg-success",
            _ => "bg-secondary"
        };
    }
}