using Proje.Adil_Staj;

namespace Adil_Staj
{
    public partial class GirisForm : Form
    {
        private readonly PlatformServisi servis;

        public GirisForm()
        {
            InitializeComponent();
            IBildirimGonder bildirim = BildirimFactory.Olustur("Eposta");
            servis = new PlatformServisi(bildirim);
            OzetGuncelle();
        }

        private void button_adayGiris_Click(object? sender, EventArgs e)
        {
            using AdayForm adayForm = new AdayForm(servis);
            this.Hide();
            adayForm.ShowDialog();
            this.Show();
            OzetGuncelle();
        }

        private void button_isverenGiris_Click(object? sender, EventArgs e)
        {
            using IsverenForm isverenForm = new IsverenForm(servis);
            this.Hide();
            isverenForm.ShowDialog();
            this.Show();
            OzetGuncelle();
        }

        private void OzetGuncelle()
        {
            int adaySayisi = 0;
            foreach (Kullanici k in servis.Kullanicilar)
            {
                if (k is Aday)
                {
                    adaySayisi++;
                }
            }

            label_ozet.Text =
                $"Aktif İlan: {servis.Ilanlar.Count}  |  Kayıtlı Aday: {adaySayisi}  |  Toplam Başvuru: {servis.Basvurular.Count}";
        }
    }
}