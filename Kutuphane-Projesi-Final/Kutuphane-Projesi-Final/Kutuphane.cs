using System;
using System.Collections.Generic;

namespace Kutuphane_Projesi_Final
{
    public class Kutuphane
    {
        public List<Kitap> Kitaplar = new List<Kitap>();
        public List<Uye> Uyeler = new List<Uye>();
        public List<Kutuphaneci> Kutuphaneciler = new List<Kutuphaneci>();

        public void KitapEkle(Kitap k)
        {
            Kitaplar.Add(k);
            KutuphaneciyiKitabaAta(k);
        }

        public void UyeOl(Uye u) { Uyeler.Add(u); }

        public void KutuphaneciEkle(Kutuphaneci k)
        {
            Kutuphaneciler.Add(k);
            // Kütüphaneci eklenince uygun kitapları tara ve ata
            foreach (var kit in Kitaplar)
            {
                if (kit.AtanmisKutuphaneci == null && kit.Turu == k.Uzmanlik)
                {
                    kit.AtanmisKutuphaneci = k;
                }
            }
        }

        public void KutuphaneciyiKitabaAta(Kitap k)
        {
            foreach (var p in Kutuphaneciler)
            {
                if (p.Uzmanlik == k.Turu)
                {
                    k.AtanmisKutuphaneci = p;
                    break;
                }
            }
        }

        public void TumKitaplariGoruntule() { foreach (var k in Kitaplar) k.KitapBilgiGoruntule(); }
        public void TumUyeleriGoruntule() { foreach (var u in Uyeler) u.BilgiGoruntule(); }
    }
}