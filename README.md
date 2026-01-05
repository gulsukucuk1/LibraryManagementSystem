# LibraryManagementSystem
🛠️ Uygulanan Teknik OOP Konseptleri
Proje, akademik gereksinimleri karşılamak adına şu dört temel OOP konusunu ve ileri seviye teknikleri kapsamaktadır:

1. Arayüzler (Interfaces)

KullaniciO arayüzü (interface), sistemdeki her aktörün sahip olması gereken ID ve Isim özelliklerini tanımlayan bir sözleşme (contract) görevi görür. Bu sayede tüm kullanıcı sınıfları ortak bir protokole bağlanmıştır.

2. Soyut Sınıflar (Abstract Classes)

TemelKullanici sınıfı abstract olarak tanımlanmıştır. Bu sınıftan doğrudan nesne üretilmesi engellenmiş (nesne almaz), sadece kalıtım yoluyla Uye ve Kutuphaneci sınıflarına temel oluşturması sağlanmıştır.


3. Sanal ve Soyut Metotlar (Virtual & Abstract Methods)

TemelKullanici içerisinde tanımlanan soyut BilgiGoruntule() metodu, türetilmiş sınıflarda (Uye ve Kutuphaneci) override edilerek çok biçimlilik (Polymorphism) sağlanmıştır. Bu yapı, her nesnenin çalışma zamanında kendi tipine uygun bilgiyi göstermesini sağlar.



4. Yıkıcı Metotlar (Destructors)
Bellek yönetimini optimize etmek adına gerekli görülen noktalarda yıkıcı metotlar (~ClassName) kullanılarak, nesne yaşam döngüsü tamamlandığında kaynakların güvenli bir şekilde serbest bırakılması hedeflenmiştir.

5. Kapsülleme (Encapsulation)
Veri güvenliği için _id ve _isim gibi alanlar private olarak tanımlanmış, bunlara erişim ise public property'ler üzerinden kontrollü bir şekilde (get ve set blokları ile) sağlanmıştır.

🚀 Proje Özellikleri ve İş Mantığı
Gelişmiş Veri Takibi: Üyelerin ödünç aldığı kitaplar, ISBN numaraları üzerinden Dictionary<string, string> veri yapısı kullanılarak takip edilmektedir.

Dinamik Ücret Hesaplama: UcretHesapla() metodu ile kitap türüne göre (Kurgu: 2, Bilim: 3, Tarih: 2, Teknoloji: 4 TL) otomatik borçlandırma yapılmaktadır.

Otomatik Görev Atama: Bir kitap sisteme eklendiğinde, uzmanlık alanı kitabın türüyle eşleşen kütüphaneci sisteme otomatik olarak "sorumlu" olarak atanır.

Envanter Yönetimi: Ödünç alma ve iade işlemlerinde stok durumları (StokDurumu) gerçek zamanlı olarak güncellenmektedir.

📂 Dosya Yapısı
KullaniciO.cs: Sistem standartlarını belirleyen arayüz.

TemelKullanici.cs: Ortak özellikleri ve soyut metotları içeren temel sınıf.

Uye.cs: Ödünç alma ve borç takibi yapan üye sınıfı.

Kutuphaneci.cs: Personel ve uzmanlık bilgilerini tutan sınıf.

Kitap.cs: Ücret hesaplama ve kitap verilerini tutan sınıf.

Kutuphane.cs: Listelerin ve iş mantığının yönetildiği ana merkez.

Program.cs: Kullanıcı etkileşimli switch-case menüsü.
