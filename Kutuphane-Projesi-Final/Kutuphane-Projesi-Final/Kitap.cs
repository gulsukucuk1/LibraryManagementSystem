using System;

namespace Kutuphane_Projesi_Final
{
    public class Kitap
    {
        public string KitapAdi { get; set; }
        public string YazarAdi { get; set; }
        public string ISBN { get; set; }
        public int StokDurumu { get; set; }
        public string Turu { get; set; }
        public Kutuphaneci AtanmisKutuphaneci { get; set; }

        public int UcretHesapla()
        {
            if (Turu == "Kurgu") return 2;
            if (Turu == "Bilim") return 3;
            if (Turu == "Tarih") return 2;
            if (Turu == "Teknoloji") return 4;
            return 1;
        }

        public void KitapBilgiGoruntule()
        {
            string sorumlu = "Atanmadı";
            if (AtanmisKutuphaneci != null) { sorumlu = AtanmisKutuphaneci.Isim; }
            Console.WriteLine("Kitap: " + KitapAdi + " | Tür: " + Turu + " | Sorumlu olarak : " + sorumlu + " atandı.");
        }
    }
}