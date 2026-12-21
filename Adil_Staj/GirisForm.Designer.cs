#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace Adil_Staj
{
    partial class GirisForm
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
            label_altbaslik = new Label();
            label_baslik = new Label();
            button_adayGiris = new Button();
            button_isverenGiris = new Button();
            panel_ozet = new Panel();
            label_ozet = new Label();
            panel_ust.SuspendLayout();
            panel_ozet.SuspendLayout();
            SuspendLayout();
            // 
            // panel_ust
            // 
            panel_ust.BackColor = Color.FromArgb(30, 58, 138);
            panel_ust.Controls.Add(label_altbaslik);
            panel_ust.Controls.Add(label_baslik);
            panel_ust.Dock = DockStyle.Top;
            panel_ust.Location = new Point(0, 0);
            panel_ust.Margin = new Padding(3, 4, 3, 4);
            panel_ust.Name = "panel_ust";
            panel_ust.Size = new Size(663, 128);
            panel_ust.TabIndex = 0;
            // 
            // label_altbaslik
            // 
            label_altbaslik.Font = new Font("Segoe UI", 9.5F);
            label_altbaslik.ForeColor = Color.FromArgb(191, 219, 254);
            label_altbaslik.Location = new Point(23, 75);
            label_altbaslik.Name = "label_altbaslik";
            label_altbaslik.Size = new Size(617, 32);
            label_altbaslik.TabIndex = 1;
            label_altbaslik.Text = "SKA 10 – Eşitsizliklerin Azaltılması | Rolünüzü seçerek devam edin";
            label_altbaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_baslik
            // 
            label_baslik.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            label_baslik.ForeColor = Color.White;
            label_baslik.Location = new Point(23, 24);
            label_baslik.Name = "label_baslik";
            label_baslik.Size = new Size(617, 48);
            label_baslik.TabIndex = 0;
            label_baslik.Text = "Adil Staj ve İş Başvuru Platformu";
            label_baslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button_adayGiris
            // 
            button_adayGiris.BackColor = Color.FromArgb(37, 99, 235);
            button_adayGiris.Cursor = Cursors.Hand;
            button_adayGiris.FlatAppearance.BorderSize = 0;
            button_adayGiris.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            button_adayGiris.FlatStyle = FlatStyle.Flat;
            button_adayGiris.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            button_adayGiris.ForeColor = Color.White;
            button_adayGiris.Location = new Point(51, 176);
            button_adayGiris.Margin = new Padding(3, 4, 3, 4);
            button_adayGiris.Name = "button_adayGiris";
            button_adayGiris.Size = new Size(263, 147);
            button_adayGiris.TabIndex = 1;
            button_adayGiris.Text = "Aday Girişi\r\n(Anonim Başvuru)";
            button_adayGiris.UseVisualStyleBackColor = false;
            button_adayGiris.Click += button_adayGiris_Click;
            // 
            // button_isverenGiris
            // 
            button_isverenGiris.BackColor = Color.FromArgb(15, 118, 110);
            button_isverenGiris.Cursor = Cursors.Hand;
            button_isverenGiris.FlatAppearance.BorderSize = 0;
            button_isverenGiris.FlatAppearance.MouseOverBackColor = Color.FromArgb(17, 94, 89);
            button_isverenGiris.FlatStyle = FlatStyle.Flat;
            button_isverenGiris.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            button_isverenGiris.ForeColor = Color.White;
            button_isverenGiris.Location = new Point(349, 176);
            button_isverenGiris.Margin = new Padding(3, 4, 3, 4);
            button_isverenGiris.Name = "button_isverenGiris";
            button_isverenGiris.Size = new Size(263, 147);
            button_isverenGiris.TabIndex = 2;
            button_isverenGiris.Text = "İşveren Girişi\r\n(İlan ve Başvurular)";
            button_isverenGiris.UseVisualStyleBackColor = false;
            button_isverenGiris.Click += button_isverenGiris_Click;
            // 
            // panel_ozet
            // 
            panel_ozet.BackColor = Color.White;
            panel_ozet.BorderStyle = BorderStyle.FixedSingle;
            panel_ozet.Controls.Add(label_ozet);
            panel_ozet.Location = new Point(51, 360);
            panel_ozet.Margin = new Padding(3, 4, 3, 4);
            panel_ozet.Name = "panel_ozet";
            panel_ozet.Size = new Size(560, 90);
            panel_ozet.TabIndex = 3;
            // 
            // label_ozet
            // 
            label_ozet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label_ozet.ForeColor = Color.FromArgb(30, 58, 138);
            label_ozet.Location = new Point(3, 27);
            label_ozet.Name = "label_ozet";
            label_ozet.Size = new Size(535, 32);
            label_ozet.TabIndex = 0;
            label_ozet.Text = "Aktif İlan: 0  |  Kayıtlı Aday: 0  |  Toplam Başvuru: 0";
            label_ozet.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 231, 255);
            ClientSize = new Size(663, 493);
            Controls.Add(panel_ozet);
            Controls.Add(button_isverenGiris);
            Controls.Add(button_adayGiris);
            Controls.Add(panel_ust);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "GirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adil Staj ve İş Başvuru Platformu — Giriş";
            panel_ust.ResumeLayout(false);
            panel_ozet.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel panel_ust;
        private Label label_baslik;
        private Label label_altbaslik;
        private Button button_adayGiris;
        private Button button_isverenGiris;
        private Panel panel_ozet;
        private Label label_ozet;
    }
}