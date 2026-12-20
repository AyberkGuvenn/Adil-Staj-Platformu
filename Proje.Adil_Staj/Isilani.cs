using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Adil_Staj
{
    public class Isilani:IOzetle
    {
        private static int ilanSayac = 0;
        private int ilanId;
        private string baslik = string.Empty;
        private string arananYetenekler = string.Empty;
        private string ilanTuru = string.Empty;

        public int IlanId
        {
            get { return ilanId; }
        }

        public string Baslik
        {
            get { return baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("İlan başlığı boş bırakılamaz!");
                baslik = value.Trim();
            }
        }

        public string ArananYetenekler
        {
            get { return arananYetenekler; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Aranan yetenekler alanı boş bırakılamaz!");
                arananYetenekler = value.Trim();
            }
        }

        public string IlanTuru
        {
            get { return ilanTuru; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Lütfen ilan türünü seçiniz!");
                ilanTuru = value;
            }
        }

        public Isilani(string baslik, string arananYetenekler, string ilanTuru)
        {
            ilanSayac++;
            this.ilanId = ilanSayac;
            this.Baslik = baslik;
            this.ArananYetenekler = arananYetenekler;
            this.IlanTuru = ilanTuru;
        }

        public string OzetBilgiGetir()
        {
            return $"[{IlanTuru}] {Baslik} (Aranan: {ArananYetenekler})";
        }
    }
}
