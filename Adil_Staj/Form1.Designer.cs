namespace Adil_Staj
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button_profil = new Button();
            groupBox1 = new GroupBox();
            numericUpDown_Tecrube = new NumericUpDown();
            textBox_yetenek = new TextBox();
            textBox_eposta = new TextBox();
            textBox_isim = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            comboAday = new ComboBox();
            label9 = new Label();
            button_filtrele = new Button();
            comboBox_Filtre = new ComboBox();
            label8 = new Label();
            listBox_aktifilan = new ListBox();
            button_basvur = new Button();
            groupBox2 = new GroupBox();
            comboBox_ilan = new ComboBox();
            textBox_ilanyetenek = new TextBox();
            textBox_ilanbaslik = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            groupBox4 = new GroupBox();
            listBox_gelenbasvuru = new ListBox();
            button_mulakat = new Button();
            button_ilan = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Tecrube).BeginInit();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // button_profil
            // 
            button_profil.Location = new Point(142, 189);
            button_profil.Name = "button_profil";
            button_profil.Size = new Size(342, 44);
            button_profil.TabIndex = 0;
            button_profil.Text = "Anonim Profil Oluştur ";
            button_profil.UseVisualStyleBackColor = true;
            button_profil.Click += button_profil_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numericUpDown_Tecrube);
            groupBox1.Controls.Add(textBox_yetenek);
            groupBox1.Controls.Add(textBox_eposta);
            groupBox1.Controls.Add(textBox_isim);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(button_profil);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(499, 630);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "ADAY PANELİ";
            // 
            // numericUpDown_Tecrube
            // 
            numericUpDown_Tecrube.Location = new Point(111, 143);
            numericUpDown_Tecrube.Name = "numericUpDown_Tecrube";
            numericUpDown_Tecrube.Size = new Size(125, 31);
            numericUpDown_Tecrube.TabIndex = 2;
            // 
            // textBox_yetenek
            // 
            textBox_yetenek.Location = new Point(111, 106);
            textBox_yetenek.Name = "textBox_yetenek";
            textBox_yetenek.Size = new Size(125, 31);
            textBox_yetenek.TabIndex = 8;
            // 
            // textBox_eposta
            // 
            textBox_eposta.Location = new Point(111, 64);
            textBox_eposta.Name = "textBox_eposta";
            textBox_eposta.Size = new Size(125, 31);
            textBox_eposta.TabIndex = 7;
            // 
            // textBox_isim
            // 
            textBox_isim.Location = new Point(111, 27);
            textBox_isim.Name = "textBox_isim";
            textBox_isim.Size = new Size(125, 31);
            textBox_isim.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(6, 149);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 5;
            label4.Text = "Tecrübe(Yıl):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(9, 113);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 4;
            label3.Text = "Yetenekler:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(9, 71);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 3;
            label2.Text = "E-Posta:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(6, 34);
            label1.Name = "label1";
            label1.Size = new Size(96, 20);
            label1.TabIndex = 2;
            label1.Text = "İsim Soyisim:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(comboAday);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(button_filtrele);
            groupBox3.Controls.Add(comboBox_Filtre);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(listBox_aktifilan);
            groupBox3.Controls.Add(button_basvur);
            groupBox3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox3.Location = new Point(6, 239);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(487, 375);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "AKTİF İLANLAR";
            // 
            // comboAday
            // 
            comboAday.FormattingEnabled = true;
            comboAday.Location = new Point(71, 248);
            comboAday.Name = "comboAday";
            comboAday.Size = new Size(407, 31);
            comboAday.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 251);
            label9.Name = "label9";
            label9.Size = new Size(56, 23);
            label9.TabIndex = 6;
            label9.Text = "Aday:";
            // 
            // button_filtrele
            // 
            button_filtrele.Location = new Point(387, 43);
            button_filtrele.Name = "button_filtrele";
            button_filtrele.Size = new Size(94, 29);
            button_filtrele.TabIndex = 5;
            button_filtrele.Text = "Filtrele";
            button_filtrele.UseVisualStyleBackColor = true;
            button_filtrele.Click += button_filtrele_Click;
            // 
            // comboBox_Filtre
            // 
            comboBox_Filtre.FormattingEnabled = true;
            comboBox_Filtre.Items.AddRange(new object[] { "Seçiniz", "Tümü", "Staj", "Part-Time", "Full-Time" });
            comboBox_Filtre.Location = new Point(92, 40);
            comboBox_Filtre.Name = "comboBox_Filtre";
            comboBox_Filtre.Size = new Size(268, 31);
            comboBox_Filtre.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(9, 43);
            label8.Name = "label8";
            label8.Size = new Size(57, 23);
            label8.TabIndex = 3;
            label8.Text = "Filtre:";
            // 
            // listBox_aktifilan
            // 
            listBox_aktifilan.FormattingEnabled = true;
            listBox_aktifilan.Location = new Point(3, 90);
            listBox_aktifilan.Name = "listBox_aktifilan";
            listBox_aktifilan.Size = new Size(475, 142);
            listBox_aktifilan.TabIndex = 2;
            // 
            // button_basvur
            // 
            button_basvur.Location = new Point(64, 314);
            button_basvur.Name = "button_basvur";
            button_basvur.Size = new Size(342, 44);
            button_basvur.TabIndex = 2;
            button_basvur.Text = "Seçili İlana Başvur";
            button_basvur.UseVisualStyleBackColor = true;
            button_basvur.Click += button_basvur_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(comboBox_ilan);
            groupBox2.Controls.Add(textBox_ilanyetenek);
            groupBox2.Controls.Add(textBox_ilanbaslik);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(groupBox4);
            groupBox2.Controls.Add(button_ilan);
            groupBox2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox2.Location = new Point(535, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(525, 630);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "İŞVEREN PANELİ";
            // 
            // comboBox_ilan
            // 
            comboBox_ilan.FormattingEnabled = true;
            comboBox_ilan.Items.AddRange(new object[] { "Seçiniz", "Staj", "Part-Time", "Full-Time" });
            comboBox_ilan.Location = new Point(152, 136);
            comboBox_ilan.Name = "comboBox_ilan";
            comboBox_ilan.Size = new Size(308, 33);
            comboBox_ilan.TabIndex = 13;
            // 
            // textBox_ilanyetenek
            // 
            textBox_ilanyetenek.Location = new Point(152, 82);
            textBox_ilanyetenek.Name = "textBox_ilanyetenek";
            textBox_ilanyetenek.Size = new Size(308, 31);
            textBox_ilanyetenek.TabIndex = 12;
            // 
            // textBox_ilanbaslik
            // 
            textBox_ilanbaslik.Location = new Point(150, 30);
            textBox_ilanbaslik.Name = "textBox_ilanbaslik";
            textBox_ilanbaslik.Size = new Size(310, 31);
            textBox_ilanbaslik.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(6, 143);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 11;
            label7.Text = "İlan Türü:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(6, 89);
            label6.Name = "label6";
            label6.Size = new Size(140, 20);
            label6.TabIndex = 10;
            label6.Text = "Aranan Yetenekler:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(6, 37);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 9;
            label5.Text = "İlan Başlığı:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(listBox_gelenbasvuru);
            groupBox4.Controls.Add(button_mulakat);
            groupBox4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            groupBox4.Location = new Point(6, 239);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(513, 375);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "GELEN BAŞVURULAR";
            // 
            // listBox_gelenbasvuru
            // 
            listBox_gelenbasvuru.FormattingEnabled = true;
            listBox_gelenbasvuru.Location = new Point(20, 43);
            listBox_gelenbasvuru.Name = "listBox_gelenbasvuru";
            listBox_gelenbasvuru.Size = new Size(487, 211);
            listBox_gelenbasvuru.TabIndex = 3;
            // 
            // button_mulakat
            // 
            button_mulakat.Location = new Point(20, 293);
            button_mulakat.Name = "button_mulakat";
            button_mulakat.Size = new Size(434, 36);
            button_mulakat.TabIndex = 3;
            button_mulakat.Text = "Mülakat Daveti Gönder ";
            button_mulakat.UseVisualStyleBackColor = true;
            button_mulakat.Click += button_mulakat_Click;
            // 
            // button_ilan
            // 
            button_ilan.Location = new Point(100, 189);
            button_ilan.Name = "button_ilan";
            button_ilan.Size = new Size(342, 44);
            button_ilan.TabIndex = 1;
            button_ilan.Text = "İlanı Yayınla ";
            button_ilan.UseVisualStyleBackColor = true;
            button_ilan.Click += button_ilan_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1114, 677);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Başvuru Formu";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Tecrube).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button_profil;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button button_ilan;
        private Button button_basvur;
        private Button button_mulakat;
        private TextBox textBox_isim;
        private Label label4;
        private Label label3;
        private Label label2;
        private NumericUpDown numericUpDown_Tecrube;
        private TextBox textBox_yetenek;
        private TextBox textBox_eposta;
        private Label label1;
        private ListBox listBox_aktifilan;
        private Label label7;
        private Label label6;
        private Label label5;
        private ComboBox comboBox_ilan;
        private TextBox textBox_ilanyetenek;
        private TextBox textBox_ilanbaslik;
        private ListBox listBox_gelenbasvuru;
        private Label label8;
        private ComboBox comboBox_Filtre;
        private ComboBox comboAday;
        private Label label9;
        private Button button_filtrele;
    }
}
