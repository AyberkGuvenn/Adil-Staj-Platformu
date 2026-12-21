using Proje.Adil_Staj;

namespace Adil_Staj
{
    public partial class IsverenForm : Form
    {
        private readonly PlatformServisi servis;
        private List<Basvuru> siraliBasvurular = new List<Basvuru>();

        public IsverenForm(PlatformServisi servis)
        {
            InitializeComponent();
            this.servis = servis ?? throw new ArgumentNullException(nameof(servis));
        }

        private void IsverenForm_Load(object? sender, EventArgs e)
        {
            comboBox_ilan.Items.Clear();
            comboBox_ilan.Items.AddRange(new object[] { "Staj", "Part-Time", "Full-Time" });
            comboBox_ilan.SelectedIndex = 0;

            YayinlananIlanlariYenile();
            BasvuruListesiniYenile();
        }

        private void button_ilan_Click(object? sender, EventArgs e)
        {
            if (comboBox_ilan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ilan türü seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string baslik = textBox_ilanbaslik.Text.Trim();
                string yetenekler = textBox_arananyetenek.Text.Trim();
                string tur = comboBox_ilan.SelectedItem.ToString() ?? string.Empty;

                Isilani yeniIlan = servis.IlanEkle(baslik, yetenekler, tur);

                textBox_ilanbaslik.Clear();
                textBox_arananyetenek.Clear();
                comboBox_ilan.SelectedIndex = 0;

                YayinlananIlanlariYenile();

                MessageBox.Show(
                    $"İlan başarıyla yayınlandı!\n{yeniIlan.Baslik} ({yeniIlan.IlanTuru})",
                    "İlan Yayınlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İlan Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_mulakat_Click(object? sender, EventArgs e)
        {
            int idx = listBox_gelenbasvuru.SelectedIndex;
            if (idx < 0 || idx >= siraliBasvurular.Count)
            {
                MessageBox.Show("Lütfen bir başvuru seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Basvuru seciliBasvuru = siraliBasvurular[idx];

            if (seciliBasvuru.DavetGonderildiMi)
            {
                MessageBox.Show("Bu adaya zaten mülakat daveti gönderilmiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"{seciliBasvuru.BasvuranAday.AnonimKodu} kodlu adaya ({seciliBasvuru.Ilan.Baslik}) mülakat daveti gönderilsin mi?",
                "Davet Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string bildirimMesaji = servis.MulakatDavetiGonder(seciliBasvuru);
                BasvuruListesiniYenile();

                MessageBox.Show(bildirimMesaji, "Davet Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Davet Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_geri_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void Basvuru_DurumDegisti(object? sender, EventArgs e)
        {
            if (sender is Basvuru b)
            {
                string mesaj = $"Son İşlem: {b.BasvuranAday.AnonimKodu} davet edildi ({b.Ilan.Baslik})";
                this.Text = $"İşveren Paneli — {mesaj}";
                label_sonIslem.Text = mesaj;
            }
        }

        private void YayinlananIlanlariYenile()
        {
            listBox_yayinlananIlanlar.Items.Clear();
            int maxGenislik = 0;

            foreach (Isilani ilan in servis.Ilanlar)
            {
                string satir = ilan.OzetBilgiGetir();
                listBox_yayinlananIlanlar.Items.Add(satir);

                int genislik = TextRenderer.MeasureText(satir, listBox_yayinlananIlanlar.Font).Width;
                if (genislik > maxGenislik)
                {
                    maxGenislik = genislik;
                }
            }

            listBox_yayinlananIlanlar.HorizontalExtent = maxGenislik + 20;
        }

        private void BasvuruListesiniYenile()
        {
            foreach (Basvuru b in siraliBasvurular)
            {
                b.DurumDegisti -= Basvuru_DurumDegisti;
            }

            siraliBasvurular = servis.UyumSiraliBasvurulariGetir();
            listBox_gelenbasvuru.Items.Clear();

            int maxGenislik = 0;
            foreach (Basvuru b in siraliBasvurular)
            {
                b.DurumDegisti += Basvuru_DurumDegisti;
                string durum = b.DavetGonderildiMi ? "Davet Edildi" : "Beklemede";
                string satir = $"%{b.UyumOrani} | {durum} | {b.OzetBilgiGetir()}";
                listBox_gelenbasvuru.Items.Add(satir);

                int genislik = TextRenderer.MeasureText(satir, listBox_gelenbasvuru.Font).Width;
                if (genislik > maxGenislik)
                {
                    maxGenislik = genislik;
                }
            }

            listBox_gelenbasvuru.HorizontalExtent = maxGenislik + 20;
        }

        private void IsverenForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            foreach (Basvuru b in siraliBasvurular)
            {
                b.DurumDegisti -= Basvuru_DurumDegisti;
            }
        }
    }
}