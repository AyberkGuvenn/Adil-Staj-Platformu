using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Adil_Staj
{
    public class SmsBildirim : IBildirimGonder
    {
        public string BildirimGonder(string alici, string mesaj)
        {
            return $"[Gizli SMS Bildirimi]\nAlıcı Kodu: {alici}\n{mesaj}";
        }
    }
}
