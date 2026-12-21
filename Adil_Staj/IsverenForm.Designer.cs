#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace Adil_Staj
{
    partial class IsverenForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel_ust = new Panel();
            button_geri = new Button();
            label_ustAlt = new Label();
            label_ustBaslik = new Label();
            groupBox_ilanOlustur = new GroupBox();
            button_ilan = new Button();
            textBox_arananyetenek = new TextBox();
            label_arananyetenek = new Label();
            comboBox_ilan = new ComboBox();
            label_ilanturu = new Label();
            textBox_ilanbaslik = new TextBox();
            label_ilanbaslik = new Label();
            groupBox_yayinlanan = new GroupBox();
            listBox_yayinlananIlanlar = new ListBox();
            groupBox_basvurular = new GroupBox();
            label_sonIslem = new Label();
            button_mulakat = new Button();
            listBox_gelenbasvuru = new ListBox();
            panel_ust.SuspendLayout();
            groupBox_ilanOlustur.SuspendLayout();
            groupBox_yayinlanan.SuspendLayout();
            groupBox_basvurular.SuspendLayout();
            SuspendLayout();
            // 
            // panel_ust
            // 
            panel_ust.BackColor = Color.FromArgb(15, 118, 110);
            panel_ust.Controls.Add(button_geri);
            panel_ust.Controls.Add(label_ustAlt);
            panel_ust.Controls.Add(label_ustBaslik);
            panel_ust.Dock = DockStyle.Top;
            panel_ust.Location = new Point(0, 0);
            panel_ust.Margin = new Padding(3, 4, 3, 4);
            panel_ust.Name = "panel_ust";
            panel_ust.Size = new Size(1029, 91);
            panel_ust.TabIndex = 0;
            // 
            // button_geri
            // 
            button_geri.BackColor = Color.White;
            button_geri.Cursor = Cursors.Hand;
            button_geri.FlatAppearance.BorderSize = 0;
            button_geri.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            button_geri.FlatStyle = FlatStyle.Flat;
            button_geri.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button_geri.ForeColor = Color.FromArgb(17, 94, 89);
            button_geri.Location = new Point(806, 23);
            button_geri.Margin = new Padding(3, 4, 3, 4);
            button_geri.Name = "button_geri";
            button_geri.Size = new Size(200, 45);
            button_geri.TabIndex = 2;
            button_geri.Text = "← Rol Seçimine Dön";
            button_geri.UseVisualStyleBackColor = false;
            button_geri.Click += button_geri_Click;
            // 
            // label_ustAlt
            // 
            label_ustAlt.Font = new Font("Segoe UI", 9F);
            label_ustAlt.ForeColor = Color.FromArgb(204, 251, 241);
            label_ustAlt.Location = new Point(25, 51);
            label_ustAlt.Name = "label_ustAlt";
            label_ustAlt.Size = new Size(754, 27);
            label_ustAlt.TabIndex = 1;
            label_ustAlt.Text = "Yeni ilan yayınlayın ve anonim başvuruları yetenek uyumuna göre değerlendirin.";
            label_ustAlt.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label_ustBaslik
            // 
            label_ustBaslik.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            label_ustBaslik.ForeColor = Color.White;
            label_ustBaslik.Location = new Point(25, 13);
            label_ustBaslik.Name = "label_ustBaslik";
            label_ustBaslik.Size = new Size(754, 37);
            label_ustBaslik.TabIndex = 0;
            label_ustBaslik.Text = "İŞVEREN PANELİ";
            label_ustBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // groupBox_ilanOlustur
            // 
            groupBox_ilanOlustur.BackColor = Color.White;
            groupBox_ilanOlustur.Controls.Add(button_ilan);
            groupBox_ilanOlustur.Controls.Add(textBox_arananyetenek);
            groupBox_ilanOlustur.Controls.Add(label_arananyetenek);
            groupBox_ilanOlustur.Controls.Add(comboBox_ilan);
            groupBox_ilanOlustur.Controls.Add(label_ilanturu);
            groupBox_ilanOlustur.Controls.Add(textBox_ilanbaslik);
            groupBox_ilanOlustur.Controls.Add(label_ilanbaslik);
            groupBox_ilanOlustur.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox_ilanOlustur.ForeColor = Color.FromArgb(17, 94, 89);
            groupBox_ilanOlustur.Location = new Point(23, 112);
            groupBox_ilanOlustur.Margin = new Padding(3, 4, 3, 4);
            groupBox_ilanOlustur.Name = "groupBox_ilanOlustur";
            groupBox_ilanOlustur.Padding = new Padding(3, 4, 3, 4);
            groupBox_ilanOlustur.Size = new Size(423, 336);
            groupBox_ilanOlustur.TabIndex = 1;
            groupBox_ilanOlustur.TabStop = false;
            groupBox_ilanOlustur.Text = "YENİ İLAN OLUŞTUR";
            // 
            // button_ilan
            // 
            button_ilan.BackColor = Color.FromArgb(15, 118, 110);
            button_ilan.Cursor = Cursors.Hand;
            button_ilan.FlatAppearance.BorderSize = 0;
            button_ilan.FlatAppearance.MouseOverBackColor = Color.FromArgb(17, 94, 89);
            button_ilan.FlatStyle = FlatStyle.Flat;
            button_ilan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button_ilan.ForeColor = Color.White;
            button_ilan.Location = new Point(19, 235);
            button_ilan.Margin = new Padding(3, 4, 3, 4);
            button_ilan.Name = "button_ilan";
            button_ilan.Size = new Size(382, 56);
            button_ilan.TabIndex = 6;
            button_ilan.Text = "İlanı Yayınla";
            button_ilan.UseVisualStyleBackColor = false;
            button_ilan.Click += button_ilan_Click;
            // 
            // textBox_arananyetenek
            // 
            textBox_arananyetenek.Font = new Font("Segoe UI", 9.5F);
            textBox_arananyetenek.ForeColor = Color.FromArgb(15, 23, 42);
            textBox_arananyetenek.Location = new Point(162, 155);
            textBox_arananyetenek.Margin = new Padding(3, 4, 3, 4);
            textBox_arananyetenek.Name = "textBox_arananyetenek";
            textBox_arananyetenek.PlaceholderText = "Örn: C#, SQL, Git";
            textBox_arananyetenek.Size = new Size(239, 29);
            textBox_arananyetenek.TabIndex = 5;
            // 
            // label_arananyetenek
            // 
            label_arananyetenek.Font = new Font("Segoe UI", 9F);
            label_arananyetenek.ForeColor = Color.FromArgb(30, 41, 59);
            label_arananyetenek.Location = new Point(21, 157);
            label_arananyetenek.Name = "label_arananyetenek";
            label_arananyetenek.Size = new Size(137, 32);
            label_arananyetenek.TabIndex = 4;
            label_arananyetenek.Text = "Aranan Yetenekler:";
            label_arananyetenek.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // comboBox_ilan
            // 
            comboBox_ilan.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_ilan.Font = new Font("Segoe UI", 9.5F);
            comboBox_ilan.ForeColor = Color.FromArgb(15, 23, 42);
            comboBox_ilan.FormattingEnabled = true;
            comboBox_ilan.Location = new Point(162, 99);
            comboBox_ilan.Margin = new Padding(3, 4, 3, 4);
            comboBox_ilan.Name = "comboBox_ilan";
            comboBox_ilan.Size = new Size(239, 29);
            comboBox_ilan.TabIndex = 3;
            // 
            // label_ilanturu
            // 
            label_ilanturu.Font = new Font("Segoe UI", 9F);
            label_ilanturu.ForeColor = Color.FromArgb(30, 41, 59);
            label_ilanturu.Location = new Point(21, 101);
            label_ilanturu.Name = "label_ilanturu";
            label_ilanturu.Size = new Size(137, 32);
            label_ilanturu.TabIndex = 2;
            label_ilanturu.Text = "İlan Türü:";
            label_ilanturu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox_ilanbaslik
            // 
            textBox_ilanbaslik.Font = new Font("Segoe UI", 9.5F);
            textBox_ilanbaslik.ForeColor = Color.FromArgb(15, 23, 42);
            textBox_ilanbaslik.Location = new Point(162, 43);
            textBox_ilanbaslik.Margin = new Padding(3, 4, 3, 4);
            textBox_ilanbaslik.Name = "textBox_ilanbaslik";
            textBox_ilanbaslik.Size = new Size(239, 29);
            textBox_ilanbaslik.TabIndex = 1;
            // 
            // label_ilanbaslik
            // 
            label_ilanbaslik.Font = new Font("Segoe UI", 9F);
            label_ilanbaslik.ForeColor = Color.FromArgb(30, 41, 59);
            label_ilanbaslik.Location = new Point(21, 45);
            label_ilanbaslik.Name = "label_ilanbaslik";
            label_ilanbaslik.Size = new Size(137, 32);
            label_ilanbaslik.TabIndex = 0;
            label_ilanbaslik.Text = "İlan Başlığı:";
            label_ilanbaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // groupBox_yayinlanan
            // 
            groupBox_yayinlanan.BackColor = Color.White;
            groupBox_yayinlanan.Controls.Add(listBox_yayinlananIlanlar);
            groupBox_yayinlanan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox_yayinlanan.ForeColor = Color.FromArgb(17, 94, 89);
            groupBox_yayinlanan.Location = new Point(23, 467);
            groupBox_yayinlanan.Margin = new Padding(3, 4, 3, 4);
            groupBox_yayinlanan.Name = "groupBox_yayinlanan";
            groupBox_yayinlanan.Padding = new Padding(3, 4, 3, 4);
            groupBox_yayinlanan.Size = new Size(423, 260);
            groupBox_yayinlanan.TabIndex = 2;
            groupBox_yayinlanan.TabStop = false;
            groupBox_yayinlanan.Text = "YAYINLADIĞIM İLANLAR";
            // 
            // listBox_yayinlananIlanlar
            // 
            listBox_yayinlananIlanlar.Font = new Font("Segoe UI", 9F);
            listBox_yayinlananIlanlar.ForeColor = Color.FromArgb(15, 23, 42);
            listBox_yayinlananIlanlar.FormattingEnabled = true;
            listBox_yayinlananIlanlar.HorizontalScrollbar = true;
            listBox_yayinlananIlanlar.Location = new Point(21, 37);
            listBox_yayinlananIlanlar.Margin = new Padding(3, 4, 3, 4);
            listBox_yayinlananIlanlar.Name = "listBox_yayinlananIlanlar";
            listBox_yayinlananIlanlar.Size = new Size(381, 184);
            listBox_yayinlananIlanlar.TabIndex = 0;
            // 
            // groupBox_basvurular
            // 
            groupBox_basvurular.BackColor = Color.White;
            groupBox_basvurular.Controls.Add(label_sonIslem);
            groupBox_basvurular.Controls.Add(button_mulakat);
            groupBox_basvurular.Controls.Add(listBox_gelenbasvuru);
            groupBox_basvurular.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox_basvurular.ForeColor = Color.FromArgb(17, 94, 89);
            groupBox_basvurular.Location = new Point(469, 112);
            groupBox_basvurular.Margin = new Padding(3, 4, 3, 4);
            groupBox_basvurular.Name = "groupBox_basvurular";
            groupBox_basvurular.Padding = new Padding(3, 4, 3, 4);
            groupBox_basvurular.Size = new Size(537, 615);
            groupBox_basvurular.TabIndex = 3;
            groupBox_basvurular.TabStop = false;
            groupBox_basvurular.Text = "GELEN BAŞVURULAR (Uyum Sıralı)";
            // 
            // label_sonIslem
            // 
            label_sonIslem.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label_sonIslem.ForeColor = Color.FromArgb(17, 94, 89);
            label_sonIslem.Location = new Point(21, 542);
            label_sonIslem.Name = "label_sonIslem";
            label_sonIslem.Size = new Size(496, 43);
            label_sonIslem.TabIndex = 3;
            label_sonIslem.Text = "Son İşlem: Henüz mülakat daveti gönderilmedi.";
            label_sonIslem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button_mulakat
            // 
            button_mulakat.BackColor = Color.FromArgb(217, 119, 6);
            button_mulakat.Cursor = Cursors.Hand;
            button_mulakat.FlatAppearance.BorderSize = 0;
            button_mulakat.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 83, 9);
            button_mulakat.FlatStyle = FlatStyle.Flat;
            button_mulakat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button_mulakat.ForeColor = Color.White;
            button_mulakat.Location = new Point(22, 472);
            button_mulakat.Margin = new Padding(3, 4, 3, 4);
            button_mulakat.Name = "button_mulakat";
            button_mulakat.Size = new Size(496, 56);
            button_mulakat.TabIndex = 2;
            button_mulakat.Text = "Mülakat Daveti Gönder";
            button_mulakat.UseVisualStyleBackColor = false;
            button_mulakat.Click += button_mulakat_Click;
            // 
            // listBox_gelenbasvuru
            // 
            listBox_gelenbasvuru.Font = new Font("Segoe UI", 9F);
            listBox_gelenbasvuru.ForeColor = Color.FromArgb(15, 23, 42);
            listBox_gelenbasvuru.FormattingEnabled = true;
            listBox_gelenbasvuru.HorizontalScrollbar = true;
            listBox_gelenbasvuru.Location = new Point(22, 45);
            listBox_gelenbasvuru.Margin = new Padding(3, 4, 3, 4);
            listBox_gelenbasvuru.Name = "listBox_gelenbasvuru";
            listBox_gelenbasvuru.Size = new Size(495, 384);
            listBox_gelenbasvuru.TabIndex = 1;
            // 
            // IsverenForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(204, 251, 241);
            ClientSize = new Size(1029, 753);
            Controls.Add(groupBox_basvurular);
            Controls.Add(groupBox_yayinlanan);
            Controls.Add(groupBox_ilanOlustur);
            Controls.Add(panel_ust);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "IsverenForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "İşveren Paneli — İlan ve Başvuru Yönetimi";
            FormClosed += IsverenForm_FormClosed;
            Load += IsverenForm_Load;
            panel_ust.ResumeLayout(false);
            groupBox_ilanOlustur.ResumeLayout(false);
            groupBox_ilanOlustur.PerformLayout();
            groupBox_yayinlanan.ResumeLayout(false);
            groupBox_basvurular.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel panel_ust;
        private Label label_ustBaslik;
        private Label label_ustAlt;
        private Button button_geri;
        private GroupBox groupBox_ilanOlustur;
        private Button button_ilan;
        private TextBox textBox_arananyetenek;
        private Label label_arananyetenek;
        private ComboBox comboBox_ilan;
        private Label label_ilanturu;
        private TextBox textBox_ilanbaslik;
        private Label label_ilanbaslik;
        private GroupBox groupBox_yayinlanan;
        private ListBox listBox_yayinlananIlanlar;
        private GroupBox groupBox_basvurular;
        private Label label_sonIslem;
        private Button button_mulakat;
        private ListBox listBox_gelenbasvuru;
    }
}