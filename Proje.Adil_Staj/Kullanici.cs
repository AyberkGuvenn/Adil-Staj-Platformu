using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Adil_Staj
{
    public abstract class Kullanici : IOzetle
    {
        public static int kullaniciSayac = 0;
        private int id;
        private string eposta = string.Empty;
        protected DateTime KayitTarihi;
        public int Id
        {
            get { return id;  }
            set { }
        }
        public string Eposta
        {
            get { return eposta; }
            set
            {
                if(string.IsNullOrEmpty(value) || !value.Contains("@"))
                    throw new Exception("Geçersiz e-posta adresi giriniz.");
                eposta = value.Trim();
            }
        }
        public Kullanici(string eposta)
        {
            kullaniciSayac++;
            this.id=kullaniciSayac;
            this.Eposta = eposta;
            this.KayitTarihi = DateTime.Now;
        }
        public abstract string RolAdiGetir();
        public virtual string OzetBilgiGetir()
        {
            return $"ID:{Id}| Eposta:{Eposta}";
        }   
    }
}
