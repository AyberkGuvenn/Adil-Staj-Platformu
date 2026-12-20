using System.Collections.Generic;
using System.Text;
using System;

namespace Proje.Adil_Staj
{
    public sealed class Basvuru : IOzetle
    {
        public event EventHandler? DurumDegisti;

        public Aday BasvuranAday { get; }
        public Isilani Ilan { get; }
        public DateTime BasvuruTarihi { get; }
        public double UyumOrani { get; }
        public bool DavetGonderildiMi { get; private set; }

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
            return $"{BasvuranAday.OzetBilgiGetir()} | Uyum: %{UyumOrani} -> {Ilan.Baslik} [{durum}]";
        }
    }
}
