using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Adil_Staj
{
    public class PlatformServisi
    {
        public List<Kullanici> Kullanicilar { get; } = new List<Kullanici>();
        public List<Isilani> Ilanlar { get; } = new List<Isilani>();
        public List<Basvuru> Basvurular { get; } = new List<Basvuru>();

        private readonly IBildirimGonder _bildirimGonderici;

        public PlatformServisi(IBildirimGonder bildirimGonderici)
        {
            if (bildirimGonderici == null)
                throw new Exception("Geçerli bir bildirim servisi sağlanmalıdır!");

            _bildirimGonderici = bildirimGonderici;
        }

        private bool EpostaGecerliMi(string eposta)
        {
            if (string.IsNullOrWhiteSpace(eposta))
                return false;

            string temiz = eposta.Trim();
            if (temiz.Contains(" "))
                return false;

            int atIndex = temiz.IndexOf('@');
            if (atIndex <= 0 || atIndex != temiz.LastIndexOf('@'))
                return false;

            string alanAdi = temiz.Substring(atIndex + 1);
            int noktaIndex = alanAdi.LastIndexOf('.');
            if (noktaIndex <= 0 || noktaIndex == alanAdi.Length - 1)
                return false;

            return true;
        }

        public Aday AdayKaydet(string adSoyad, string eposta, int tecrubeYili, string yetenekler)
        {
            if (!EpostaGecerliMi(eposta))
                throw new Exception("Geçerli bir e-posta adresi giriniz! (Örn: ad@mail.com)");

            string temizEposta = eposta.Trim();
            foreach (Kullanici k in Kullanicilar)
            {
                if (string.Equals(k.Eposta, temizEposta, StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Bu e-posta adresi ile zaten kayıt olunmuş!");
            }

            Aday yeniAday = new Aday(adSoyad, temizEposta, tecrubeYili, yetenekler);
            Kullanicilar.Add(yeniAday);
            return yeniAday;
        }

        public Isveren IsverenKaydet(string eposta, string sirketAdi)
        {
            if (!EpostaGecerliMi(eposta))
                throw new Exception("Geçerli bir e-posta adresi giriniz! (Örn: ik@sirket.com)");

            string temizEposta = eposta.Trim();
            foreach (Kullanici k in Kullanicilar)
            {
                if (string.Equals(k.Eposta, temizEposta, StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Bu e-posta adresi ile zaten kayıt olunmuş!");
            }

            Isveren yeniIsveren = new Isveren(temizEposta, sirketAdi);
            Kullanicilar.Add(yeniIsveren);
            return yeniIsveren;
        }

        public Isilani IlanEkle(string baslik, string arananYetenekler, string ilanTuru)
        {
            Isilani yeniIlan = new Isilani(baslik, arananYetenekler, ilanTuru);
            Ilanlar.Add(yeniIlan);
            return yeniIlan;
        }

        public Basvuru BasvuruYap(Aday aday, Isilani ilan)
        {
            if (aday == null || ilan == null)
                throw new Exception("Başvuru için geçerli aday ve ilan seçilmelidir!");

            foreach (Basvuru b in Basvurular)
            {
                if (b.BasvuranAday.Id == aday.Id && b.Ilan.IlanId == ilan.IlanId)
                    throw new Exception("Bu ilana zaten başvuru yaptınız!");
            }

            Basvuru yeniBasvuru = new Basvuru(aday, ilan);
            Basvurular.Add(yeniBasvuru);
            return yeniBasvuru;
        }

        public string MulakatDavetiGonder(Basvuru basvuru)
        {
            if (basvuru == null)
                throw new Exception("Lütfen bir başvuru seçiniz!");

            if (basvuru.DavetGonderildiMi)
                throw new Exception("Bu adaya zaten mülakat daveti gönderilmiş!");

            basvuru.DavetIsaretle();

            string mesaj = $"{basvuru.Ilan.Baslik} ilanı için mülakata davet edildiniz. (Uyum: %{basvuru.UyumOrani})";
            return _bildirimGonderici.BildirimGonder(basvuru.BasvuranAday.AnonimKodu, mesaj);
        }

        public List<Isilani> TureGoreIlanlariGetir(string ilanTuru)
        {
            List<Isilani> filtrelenmis = new List<Isilani>();

            foreach (Isilani ilan in Ilanlar)
            {
                if (ilan.IlanTuru == ilanTuru)
                    filtrelenmis.Add(ilan);
            }

            return filtrelenmis;
        }

        public List<Basvuru> UyumSiraliBasvurulariGetir()
        {
            List<Basvuru> sirali = new List<Basvuru>(Basvurular);

            for (int i = 0; i < sirali.Count - 1; i++)
            {
                for (int j = i + 1; j < sirali.Count; j++)
                {
                    if (sirali[j].UyumOrani > sirali[i].UyumOrani)
                    {
                        Basvuru gecici = sirali[i];
                        sirali[i] = sirali[j];
                        sirali[j] = gecici;
                    }
                }
            }

            return sirali;
        }
        public List<string> TumKullaniciOzetleriGetir()
        {
            List<string> ozetler = new List<string>();
            foreach (Kullanici k in Kullanicilar)
            {
                ozetler.Add($"{k.RolAdiGetir()} -> {k.OzetBilgiGetir()}");
            }
            return ozetler;
        }
    }
}