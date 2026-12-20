using System;
using System.Collections.Generic;
using System.Text;

namespace Proje.Adil_Staj
{
    public static class BildirimFactory
    {
        public static IBildirimGonder Olustur(string tur)
        {
            if (string.Equals(tur, "SMS", StringComparison.OrdinalIgnoreCase))
                return new SmsBildirim();

            return new EpostaBildirim();
        }
    }
}
