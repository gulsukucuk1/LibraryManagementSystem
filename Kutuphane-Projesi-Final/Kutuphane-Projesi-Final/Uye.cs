using System;
using System.Collections.Generic;

namespace Kutuphane_Projesi_Final
{
    public class Uye : TemelKullanici
    {
        public string UyelikTipi { get; set; }
        public double Ucret { get; set; }
        public Dictionary<string, string> OduncKitaplar = new Dictionary<string, string>();

        public override void BilgiGoruntule()
        {
            Console.WriteLine("[Üye] ID: " + ID + " | İsim: " + Isim + " | Borç: " + Ucret);
        }

        public void OduncAl(Kitap kitap)
        {
            OduncKitaplar.Add(kitap.ISBN, kitap.KitapAdi);
            Ucret = Ucret + kitap.UcretHesapla();
        }

        public void İadeEt(string isbn)
        {
            if (OduncKitaplar.ContainsKey(isbn))
            {
                OduncKitaplar.Remove(isbn);
            }
        }
    }
}