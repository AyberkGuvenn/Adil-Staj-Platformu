using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Adil_Staj
{
    public class Isveren :Kullanici
    {
        private string sirketAdi;
        public string SirketAdi
        {
            get { return sirketAdi; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new Exception("Şirket adı boş olamaz.");
                sirketAdi = value.Trim();
            }
        }
        public Isveren(string eposta, string sirketAdi) : base(eposta)
        {
            this.SirketAdi = sirketAdi;
        }
        public override string RolAdiGetir()
        {
            return "İşveren";
        }
        public override string OzetBilgiGetir()
        {
            return $"Şirket: {SirketAdi} | {base.OzetBilgiGetir()} | Kayıt: {KayitTarihi:dd.MM.yyyy}";
        }
    }
}
