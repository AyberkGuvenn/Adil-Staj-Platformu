using System;

namespace Proje.Adil_Staj
{
    public class Aday : Kullanici, IYetenekEslestir
    {
        private const int MIN_AD_UZUNLUK = 3;
        private static int adaySayac = 0;
        private string gercekAdSoyad = string.Empty;
        private int tecrubeYili;
        private string yetenekler = string.Empty;
        private string anonimKodu = string.Empty;
        private string githubLinki = string.Empty;
        private string anonimProjeOzeti = string.Empty;

        public string GercekAdSoyad
        {
            get { return gercekAdSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < MIN_AD_UZUNLUK)
                    throw new Exception($"İsim soyisim en az {MIN_AD_UZUNLUK} karakter olmalıdır!");
                gercekAdSoyad = value.Trim();
            }
        }

        public int TecrubeYili
        {
            get { return tecrubeYili; }
            set
            {
                if (value < 0)
                    throw new Exception("Tecrübe yılı negatif olamaz!");
                tecrubeYili = value;
            }
        }

        public string Yetenekler
        {
            get { return yetenekler; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Yetenekler boş olamaz!");
                yetenekler = value.Trim();
            }
        }

        public string AnonimKodu
        {
            get { return anonimKodu; }
            set { }
        }

        public string GitHubLinki
        {
            get { return githubLinki; }
            set { githubLinki = string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim(); }
        }

        public string AnonimProjeOzeti
        {
            get { return anonimProjeOzeti; }
            set { anonimProjeOzeti = string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim(); }
        }

        public Aday(string gercekAdSoyad, string eposta, int tecrubeYili, string yetenekler)
            : this(gercekAdSoyad, eposta, tecrubeYili, yetenekler, string.Empty, string.Empty)
        {
        }

        public Aday(string gercekAdSoyad, string eposta, int tecrubeYili, string yetenekler, string githubLinki, string anonimProjeOzeti)
            : base(eposta)
        {
            this.GercekAdSoyad = gercekAdSoyad;
            this.TecrubeYili = tecrubeYili;
            this.Yetenekler = yetenekler;
            this.GitHubLinki = githubLinki;
            this.AnonimProjeOzeti = anonimProjeOzeti;
            adaySayac++;
            this.anonimKodu = $"ADAY-{adaySayac:D3}";
        }

        public override string RolAdiGetir()
        {
            return "Aday";
        }

        public double UyumOraniHesapla(string arananyetenekler)
        {
            if (string.IsNullOrWhiteSpace(arananyetenekler))
                return 0;

            string[] arananDizi = arananyetenekler.Split(',');
            string[] adayDizi = Yetenekler.Split(',');

            int arananSayisi = 0;
            int eslesenSayisi = 0;
            foreach (string arananHam in arananDizi)
            {
                string aranan = arananHam.Trim();
                if (string.IsNullOrEmpty(aranan))
                    continue;

                arananSayisi++;

                for (int i = 0; i < adayDizi.Length; i++)
                {
                    if (string.Compare(aranan, adayDizi[i].Trim(), StringComparison.OrdinalIgnoreCase) == 0)
                    {
                        eslesenSayisi++;
                        break;
                    }
                }
            }

            if (arananSayisi == 0)
                return 0;

            return Math.Round((double)eslesenSayisi / arananSayisi * 100, 1);
        }

        public override string OzetBilgiGetir()
        {
            return $"{AnonimKodu} | Tecrübe: {TecrubeYili} Yıl | Yetenekler: {Yetenekler} | Tarih: {KayitTarihi:dd.MM.yyyy}";
        }
    }
}