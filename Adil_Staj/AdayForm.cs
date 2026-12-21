using Proje.Adil_Staj;

namespace Adil_Staj
{
    public partial class AdayForm : Form
    {
        private readonly PlatformServisi servis;
        private List<Aday> adayListesi = new List<Aday>();
        private List<Isilani> gorunenIlanlar = new List<Isilani>();

        public AdayForm(PlatformServisi servis)
        {
            InitializeComponent();
            this.servis = servis ?? throw new ArgumentNullException(nameof(servis));
        }

        private void AdayForm_Load(object? sender, EventArgs e)
        {
            comboBox_filtre.Items.Clear();
            comboBox_filtre.Items.AddRange(new object[] { "Tümü", "Staj", "Part-Time", "Full-Time" });
            comboBox_filtre.SelectedIndex = 0;

            AdayListesiniYenile();
            IlanListesiniYenile("Tümü");
            BasvurularimiYenile();
        }

        private async void button_profil_Click(object? sender, EventArgs e)
        {
            string isim = textBox_isim.Text.Trim();
            string eposta = textBox_eposta.Text.Trim();
            string githubLinki = textBox_github.Text.Trim();
            int tecrube = (int)numericUpDown_tecrube.Value;

            if (string.IsNullOrWhiteSpace(isim) || isim.Length < 3)
            {
                MessageBox.Show("İsim soyisim en az 3 karakter olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(eposta) || !eposta.Contains("@") || !eposta.Contains("."))
            {
                MessageBox.Show("Geçerli bir e-posta adresi giriniz! (Örn: ad@mail.com)", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (Kullanici k in servis.Kullanicilar)
            {
                if (string.Equals(k.Eposta, eposta, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Bu e-posta adresi ile zaten kayıt olunmuş!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                GitHubServisi.KullaniciAdiAyikla(githubLinki);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "GitHub Link Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            button_profil.Enabled = false;
            button_profil.Text = "GitHub Analiz Ediliyor...";
            label_durum.Text = "Durum: Herkese açık repolar taranıyor...";
            Cursor = Cursors.WaitCursor;

            try
            {
                GitHubProfilOzeti profil = await servis.GitHubProfilAnalizEtAsync(githubLinki);

                if (IsDisposed)
                    return;

                string tespitEdilenler = profil.YetenekMetniOlustur();
                Aday yeniAday = servis.AdayKaydet(
                    isim,
                    eposta,
                    tecrube,
                    tespitEdilenler,
                    githubLinki,
                    profil.AnonimOzetMetni);

                textBox_isim.Clear();
                textBox_eposta.Clear();
                textBox_github.Clear();
                numericUpDown_tecrube.Value = 0;

                AdayListesiniYenile(yeniAday);
                label_durum.Text = $"Durum: {yeniAday.AnonimKodu} oluşturuldu ({profil.Repolar.Count} repo tarandı).";

                button_profil.Enabled = true;
                button_profil.Text = "GitHub Analiz Et ve Profil Oluştur";
                Cursor = Cursors.Default;

                MessageBox.Show(
                    $"Anonim profil oluşturuldu!\nKodunuz: {yeniAday.AnonimKodu}\nTaranan Repo: {profil.Repolar.Count}\nAlgılanan Teknolojiler: {tespitEdilenler}",
                    "Profil Oluşturuldu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    label_durum.Text = "Durum: Analiz başarısız oldu.";
                    button_profil.Enabled = true;
                    button_profil.Text = "GitHub Analiz Et ve Profil Oluştur";
                    Cursor = Cursors.Default;
                    MessageBox.Show(ex.Message, "Profil Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    button_profil.Enabled = true;
                    button_profil.Text = "GitHub Analiz Et ve Profil Oluştur";
                    Cursor = Cursors.Default;
                }
            }
        }

        private void button_filtre_Click(object? sender, EventArgs e)
        {
            string seciliTur = comboBox_filtre.SelectedItem?.ToString() ?? "Tümü";
            IlanListesiniYenile(seciliTur);
        }

        private async void button_basvur_Click(object? sender, EventArgs e)
        {
            int adayIndex = comboBox_aday.SelectedIndex;
            if (adayIndex < 0 || adayIndex >= adayListesi.Count)
            {
                MessageBox.Show("Lütfen önce bir anonim aday profili oluşturup seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ilanIndex = listBox_aktifilan.SelectedIndex;
            if (ilanIndex < 0 || ilanIndex >= gorunenIlanlar.Count)
            {
                MessageBox.Show("Lütfen başvurmak istediğiniz ilanı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Aday seciliAday = adayListesi[adayIndex];
            Isilani seciliIlan = gorunenIlanlar[ilanIndex];

            foreach (Basvuru b in servis.Basvurular)
            {
                if (b.BasvuranAday.Id == seciliAday.Id && b.Ilan.IlanId == seciliIlan.IlanId)
                {
                    MessageBox.Show("Bu ilana zaten başvuru yaptınız!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            button_basvur.Enabled = false;
            button_basvur.Text = "AI Uyum Analizi Yapılıyor...";
            label_durum.Text = "Durum: Projeler ilan kriterleriyle karşılaştırılıyor...";
            Cursor = Cursors.WaitCursor;

            try
            {
                DegerlendirmeSonucu sonuc = await servis.AdayIlanUyumDegerlendirAsync(seciliAday, seciliIlan);

                if (IsDisposed)
                    return;

                Basvuru yeniBasvuru = servis.BasvuruYap(seciliAday, seciliIlan);
                yeniBasvuru.DegerlendirmeUygula(sonuc);

                BasvurularimiYenile();
                label_durum.Text = $"Durum: Başvuru tamamlandı ({seciliAday.AnonimKodu} -> %{sonuc.UyumOrani}).";

                button_basvur.Enabled = true;
                button_basvur.Text = "Seçili İlana Başvur (AI Uyum Analizi)";
                Cursor = Cursors.Default;

                MessageBox.Show(
                    $"Başvuru alındı!\nAday: {seciliAday.AnonimKodu}\nİlan: {seciliIlan.Baslik}\nUyum: %{sonuc.UyumOrani}\nKaynak: {sonuc.Kaynak}\nGerekçe: {sonuc.Gerekce}",
                    "Başvuru Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    label_durum.Text = "Durum: Başvuru sırasında hata oluştu.";
                    button_basvur.Enabled = true;
                    button_basvur.Text = "Seçili İlana Başvur (AI Uyum Analizi)";
                    Cursor = Cursors.Default;
                    MessageBox.Show(ex.Message, "Başvuru Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    button_basvur.Enabled = true;
                    button_basvur.Text = "Seçili İlana Başvur (AI Uyum Analizi)";
                    Cursor = Cursors.Default;
                }
            }
        }

        private void comboBox_aday_SelectedIndexChanged(object? sender, EventArgs e)
        {
            BasvurularimiYenile();
        }

        private void button_geri_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void AdayListesiniYenile(Aday? secilecekAday = null)
        {
            Aday? oncekiSecili = secilecekAday;
            if (oncekiSecili == null && comboBox_aday.SelectedIndex >= 0 && comboBox_aday.SelectedIndex < adayListesi.Count)
            {
                oncekiSecili = adayListesi[comboBox_aday.SelectedIndex];
            }

            adayListesi.Clear();
            comboBox_aday.Items.Clear();

            int secilecekIndex = -1;
            foreach (Kullanici k in servis.Kullanicilar)
            {
                if (k is Aday a)
                {
                    adayListesi.Add(a);
                    comboBox_aday.Items.Add($"{a.AnonimKodu} — {a.Yetenekler}");
                    if (oncekiSecili != null && a.Id == oncekiSecili.Id)
                    {
                        secilecekIndex = adayListesi.Count - 1;
                    }
                }
            }

            if (secilecekIndex >= 0)
            {
                comboBox_aday.SelectedIndex = secilecekIndex;
            }
            else if (adayListesi.Count > 0)
            {
                comboBox_aday.SelectedIndex = adayListesi.Count - 1;
            }
        }

        private void IlanListesiniYenile(string tur)
        {
            if (tur == "Tümü")
            {
                gorunenIlanlar = new List<Isilani>(servis.Ilanlar);
            }
            else
            {
                gorunenIlanlar = servis.TureGoreIlanlariGetir(tur);
            }

            listBox_aktifilan.Items.Clear();
            int maxGenislik = 0;

            foreach (Isilani ilan in gorunenIlanlar)
            {
                string satir = ilan.OzetBilgiGetir();
                listBox_aktifilan.Items.Add(satir);

                int genislik = TextRenderer.MeasureText(satir, listBox_aktifilan.Font).Width;
                if (genislik > maxGenislik)
                {
                    maxGenislik = genislik;
                }
            }

            listBox_aktifilan.HorizontalExtent = maxGenislik + 20;
        }

        private void BasvurularimiYenile()
        {
            listBox_basvurularim.Items.Clear();

            int idx = comboBox_aday.SelectedIndex;
            if (idx < 0 || idx >= adayListesi.Count)
            {
                listBox_basvurularim.HorizontalExtent = 0;
                return;
            }

            Aday seciliAday = adayListesi[idx];
            int maxGenislik = 0;

            foreach (Basvuru b in servis.Basvurular)
            {
                if (b.BasvuranAday.Id == seciliAday.Id)
                {
                    string satir = b.OzetBilgiGetir();
                    listBox_basvurularim.Items.Add(satir);

                    int genislik = TextRenderer.MeasureText(satir, listBox_basvurularim.Font).Width;
                    if (genislik > maxGenislik)
                    {
                        maxGenislik = genislik;
                    }
                }
            }

            listBox_basvurularim.HorizontalExtent = maxGenislik + 20;
        }
    }
}