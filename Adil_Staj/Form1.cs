using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Proje.Adil_Staj;

// Proje Adı: Adil Staj ve İş Başvuru Platformu
// Amaç (SKA 10): İşe alım süreçlerinde yaş, cinsiyet, fotoğraf veya okul ismi gibi
// kişisel bilgileri gizleyerek adayların ön yargısız, torpilsiz, tamamen tecrübe ve yeteneklerine göre değerlendirilmesini sağlamak.
// Yetki 1: Aday / Yetki 2: İşveren

namespace Adil_Staj
{
    public partial class Form1 : Form
    {
        private readonly PlatformServisi servis;
        private List<Basvuru> siraliBasvurular = new List<Basvuru>();
        private List<Isilani> gorunenIlanlar = new List<Isilani>();

        public Form1()
        {
            InitializeComponent();
            IBildirimGonder bildirim = BildirimFactory.Olustur("Eposta");
            servis = new PlatformServisi(bildirim);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox_ilan.DropDownStyle = ComboBoxStyle.DropDownList;
            if (comboBox_ilan.Items.Count > 0)
                comboBox_ilan.SelectedIndex = 0;

            // Filtre kutusunda "Seçiniz" kaldıysa kaldırıp doğrudan "Tümü" ile başlat
            comboBox_Filtre.Items.Remove("Seçiniz");
            comboBox_Filtre.DropDownStyle = ComboBoxStyle.DropDownList;
            if (comboBox_Filtre.Items.Contains("Tümü"))
                comboBox_Filtre.SelectedItem = "Tümü";
            else if (comboBox_Filtre.Items.Count > 0)
                comboBox_Filtre.SelectedIndex = 0;

            // SKA 10: Açılır listede adayın gerçek adı yerine anonim kodu görünür
            comboAday.DisplayMember = "AnonimKodu";
            comboAday.DropDownStyle = ComboBoxStyle.DropDownList;

            // Uzun ilan ve başvuru satırlarının sağdan kesilmemesi için
            listBox_aktifilan.HorizontalScrollbar = true;
            listBox_gelenbasvuru.HorizontalScrollbar = true;
        }

        private void button_ilan_Click(object sender, EventArgs e)
        {
            if (comboBox_ilan.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir ilan türü seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string baslik = textBox_ilanbaslik.Text.Trim();
                string yetenekler = textBox_ilanyetenek.Text.Trim();
                string tur = comboBox_ilan.SelectedItem?.ToString()?.Trim() ?? string.Empty;

                servis.IlanEkle(baslik, yetenekler, tur);

                textBox_ilanbaslik.Clear();
                textBox_ilanyetenek.Clear();
                comboBox_ilan.SelectedIndex = 0;

                if (comboBox_Filtre.Items.Contains("Tümü"))
                    comboBox_Filtre.SelectedItem = "Tümü";
                else if (comboBox_Filtre.Items.Count > 0)
                    comboBox_Filtre.SelectedIndex = 0;

                IlanListesiniYenile(servis.Ilanlar);
                this.Text = $"Başvuru Formu - İlan Yayınlandı: {baslik}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İlan Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_filtrele_Click(object sender, EventArgs e)
        {
            string secilenTur = comboBox_Filtre.SelectedItem?.ToString()?.Trim() ?? "Tümü";

            if (secilenTur == "Tümü")
            {
                IlanListesiniYenile(servis.Ilanlar);
            }
            else
            {
                List<Isilani> filtrelenmis = servis.TureGoreIlanlariGetir(secilenTur);
                IlanListesiniYenile(filtrelenmis);
            }
        }

        private void button_profil_Click(object sender, EventArgs e)
        {
            try
            {
                int tecrube = (int)numericUpDown_Tecrube.Value;

                Aday yeniAday = servis.AdayKaydet(
                    textBox_isim.Text.Trim(),
                    textBox_eposta.Text.Trim(),
                    tecrube,
                    textBox_yetenek.Text.Trim());

                comboAday.Items.Add(yeniAday);
                comboAday.SelectedItem = yeniAday;

                textBox_isim.Clear();
                textBox_eposta.Clear();
                textBox_yetenek.Clear();
                numericUpDown_Tecrube.Value = 0;

                this.Text = $"Başvuru Formu - Son Aday: {yeniAday.AnonimKodu}";
                MessageBox.Show(
                    $"Anonim profil oluşturuldu!\nAnonim Kodunuz: {yeniAday.AnonimKodu}",
                    "Profil Oluşturuldu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_basvur_Click(object sender, EventArgs e)
        {
            if (comboAday.SelectedItem is not Aday seciliAday)
            {
                MessageBox.Show("Lütfen önce bir aday oluşturup seçiniz.", "Aday Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ilanIndex = listBox_aktifilan.SelectedIndex;
            if (ilanIndex < 0 || ilanIndex >= gorunenIlanlar.Count)
            {
                MessageBox.Show("Lütfen listeden başvurmak istediğiniz ilanı seçiniz.", "İlan Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Isilani seciliIlan = gorunenIlanlar[ilanIndex];
                Basvuru yeniBasvuru = servis.BasvuruYap(seciliAday, seciliIlan);

                // Observer Pattern: mülakat daveti verildiğinde form başlığını günceller
                yeniBasvuru.DurumDegisti += Basvuru_DurumDegisti;

                BasvuruListesiniYenile();
                this.Text = $"Başvuru Formu - {seciliAday.AnonimKodu} başvurdu (%{yeniBasvuru.UyumOrani})";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Başvuru Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_mulakat_Click(object sender, EventArgs e)
        {
            int idx = listBox_gelenbasvuru.SelectedIndex;
            if (idx < 0 || idx >= siraliBasvurular.Count)
            {
                MessageBox.Show("Lütfen listeden bir başvuru seçiniz.", "Seçim Yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Basvuru seciliBasvuru = siraliBasvurular[idx];

            if (seciliBasvuru.DavetGonderildiMi)
            {
                MessageBox.Show("Bu adaya zaten mülakat daveti gönderilmiş.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"{seciliBasvuru.BasvuranAday.AnonimKodu} kodlu adaya (Uyum: %{seciliBasvuru.UyumOrani}) mülakat daveti gönderilsin mi?",
                "Davet Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                string bildirimMesaji = servis.MulakatDavetiGonder(seciliBasvuru);
                BasvuruListesiniYenile();

                MessageBox.Show(bildirimMesaji, "Davet Gönderildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Davet Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Basvuru_DurumDegisti(object? sender, EventArgs e)
        {
            if (sender is Basvuru b)
            {
                this.Text = $"Başvuru Formu - {b.BasvuranAday.AnonimKodu} davet edildi";
            }
        }

        private void IlanListesiniYenile(List<Isilani> liste)
        {
            gorunenIlanlar = new List<Isilani>(liste);
            listBox_aktifilan.Items.Clear();

            int enGenis = 0;
            foreach (Isilani ilan in gorunenIlanlar)
            {
                string satir = ilan.OzetBilgiGetir();
                listBox_aktifilan.Items.Add(satir);

                int genislik = TextRenderer.MeasureText(satir, listBox_aktifilan.Font).Width;
                if (genislik > enGenis)
                    enGenis = genislik;
            }

            listBox_aktifilan.HorizontalExtent = enGenis + 16;
        }

        private void BasvuruListesiniYenile()
        {
            siraliBasvurular = servis.UyumSiraliBasvurulariGetir();
            listBox_gelenbasvuru.Items.Clear();

            int enGenis = 0;
            foreach (Basvuru b in siraliBasvurular)
            {
                string durum = b.DavetGonderildiMi ? "Davet Edildi" : "Beklemede";
                string satir = $"%{b.UyumOrani} | {durum} | {b.OzetBilgiGetir()}";
                listBox_gelenbasvuru.Items.Add(satir);

                int genislik = TextRenderer.MeasureText(satir, listBox_gelenbasvuru.Font).Width;
                if (genislik > enGenis)
                    enGenis = genislik;
            }

            listBox_gelenbasvuru.HorizontalExtent = enGenis + 16;
        }
    }
}