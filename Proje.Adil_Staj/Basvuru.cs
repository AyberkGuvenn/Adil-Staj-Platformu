using System;

namespace Proje.Adil_Staj
{
    public sealed class Basvuru : IOzetle
    {
        public event EventHandler? DurumDegisti;

        public Aday BasvuranAday { get; }
        public Isilani Ilan { get; }
        public DateTime BasvuruTarihi { get; }
        public double UyumOrani { get; private set; }
        public bool DavetGonderildiMi { get; private set; }
        public string AiGerekce { get; private set; } = string.Empty;
        public string DegerlendirmeKaynagi { get; private set; } = string.Empty;

        public Basvuru(Aday basvuranAday, Isilani ilan)
        {
            if (basvuranAday == null || ilan == null)
                throw new Exception("Başvuru için geçerli aday ve ilan seçilmelidir!");

            this.BasvuranAday = basvuranAday;
            this.Ilan = ilan;
            this.BasvuruTarihi = DateTime.Now;
            this.UyumOrani = basvuranAday.UyumOraniHesapla(ilan.ArananYetenekler);
            this.DavetGonderildiMi = false;
        }

        public void DegerlendirmeUygula(DegerlendirmeSonucu sonuc)
        {
            if (sonuc == null)
                throw new Exception("Geçerli bir değerlendirme sonucu sağlanmalıdır!");

            UyumOrani = sonuc.UyumOrani;
            AiGerekce = sonuc.Gerekce ?? string.Empty;
            DegerlendirmeKaynagi = sonuc.Kaynak ?? string.Empty;
        }

        public void DavetIsaretle()
        {
            if (DavetGonderildiMi)
                return;

            DavetGonderildiMi = true;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        public string OzetBilgiGetir()
        {
            string durum = DavetGonderildiMi ? "Davet Gönderildi" : "Değerlendirmede";
            string temel = $"{BasvuranAday.OzetBilgiGetir()} | Uyum: %{UyumOrani} -> {Ilan.Baslik} [{durum}]";

            if (!string.IsNullOrWhiteSpace(AiGerekce))
            {
                string kaynakBilgi = string.IsNullOrWhiteSpace(DegerlendirmeKaynagi) ? "Analiz" : DegerlendirmeKaynagi;
                return $"{temel} | {kaynakBilgi}: {AiGerekce}";
            }

            return temel;
        }
    }
}