using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proje.Adil_Staj
{
    public class DegerlendirmeSonucu
    {
        public double UyumOrani { get; set; }
        public List<string> CikarilanYetenekler { get; set; } = new List<string>();
        public string Gerekce { get; set; } = string.Empty;
        public string Kaynak { get; set; } = string.Empty;
    }

    public interface IAiDegerlendirici
    {
        Task<DegerlendirmeSonucu> DegerlendirAsync(
            string adayYetenekler,
            string anonimProjeOzeti,
            int tecrubeYili,
            string ilanBaslik,
            string arananYetenekler);
    }
}