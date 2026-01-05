using System;
using Kutuphane_Projesi_Final;

class Program
{
    static void Main(string[] args)
    {
        Kutuphane sistem = new Kutuphane();
        bool devam = true;

        while (devam)
        {
            Console.WriteLine("\n1-Kitap Ekle\n2-Uye Ekle\n3-Kutuphaneci Ekle\n4-Odunc Al\n5-Iade Et\n6-Kitaplari Listele\n7-Uyeleri Listele\n0-Cikis");
            Console.Write("Secim: ");
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    Kitap k = new Kitap();
                    Console.Write("Kitap Adi: "); k.KitapAdi = Console.ReadLine();
                    Console.Write("Tür(Bilim, Kurgu, Tarih, Teknoloji): "); k.Turu = Console.ReadLine();
                    Console.Write("ISBN: "); k.ISBN = Console.ReadLine();
                    Console.Write("Stok: "); k.StokDurumu = int.Parse(Console.ReadLine());
                    sistem.KitapEkle(k);
                    break;
                case "2":
                    Uye u = new Uye();
                    Console.Write("Isim: "); u.Isim = Console.ReadLine();
                    Console.Write("ID: "); u.ID = int.Parse(Console.ReadLine());
                    sistem.UyeOl(u);
                    break;
                case "3":
                    Kutuphaneci p = new Kutuphaneci();
                    Console.Write("Isim: "); p.Isim = Console.ReadLine();
                    Console.Write("ID: "); p.ID = int.Parse(Console.ReadLine());
                    Console.Write("Maas: "); p.Maas = double.Parse(Console.ReadLine());
                    Console.Write("Uzmanlik(Bilim, Kurgu, Tarih, Teknoloji): "); p.Uzmanlik = Console.ReadLine();
                    sistem.KutuphaneciEkle(p);
                    break;
                case "4":
                    Console.Write("Uye ID: "); int uid = int.Parse(Console.ReadLine());
                    Console.Write("ISBN: "); string isbn = Console.ReadLine();
                    Uye sec_u = null;
                    foreach (var uitem in sistem.Uyeler) { if (uitem.ID == uid) sec_u = uitem; }
                    Kitap sec_k = null;
                    foreach (var kitem in sistem.Kitaplar) { if (kitem.ISBN == isbn) sec_k = kitem; }

                    if (sec_u != null && sec_k != null && sec_k.StokDurumu > 0)
                    {
                        sec_u.OduncAl(sec_k);
                        sec_k.StokDurumu--;
                        string sorumlu = (sec_k.AtanmisKutuphaneci != null) ? sec_k.AtanmisKutuphaneci.Isim : "Yok";
                        Console.WriteLine("Kitap Verildi. Sorumlu olarak: " + sorumlu + " atandı."); 
                    }
                    break;
                case "6":
                    sistem.TumKitaplariGoruntule(); 
                    break;
                case "7":
                     sistem.TumUyeleriGoruntule(); 
                    break;
                case "0":
                    devam = false;
                    break;
            }
        }
    }
}