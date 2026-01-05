namespace Kutuphane_Projesi_Final
{
    public abstract class TemelKullanici : KullaniciO
    {
        private int _id;
        private string _isim;

        public int ID { get { return _id; } set { _id = value; } }
        public string Isim { get { return _isim; } set { _isim = value; } }

        public abstract void BilgiGoruntule();
    }
}