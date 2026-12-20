using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Adil_Staj
{
    public class EpostaBildirim : IBildirimGonder
    {
        public string BildirimGonder(string alici, string mesaj)
        {
            return $"[Gizli E-posta Bildirimi]\nAlıcı Kodu: {alici}\n{mesaj}";
        }
    }
}
