using System;

namespace Kutuphane_Projesi_Final
{
    public class Kutuphaneci : TemelKullanici
    {
        public double Maas { get; set; }
        public string Uzmanlik { get; set; }

        public override void BilgiGoruntule()
        {
            Console.WriteLine("[Kütüphaneci] ID: " + ID + " | İsim: " + Isim + " | Uzmanlık: " + Uzmanlik + " | Maaş: " + Maas);
        }
    }
}