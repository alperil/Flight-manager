using FlightOperationManager.Models;
using System;
using System.IO;
using System.Windows.Forms;

namespace FlightOperationManager
{
    partial class DelayForm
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

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            this.lblUcusBilgi = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbUcusSecimi = new System.Windows.Forms.ComboBox();
            this.nudGecikmeSure = new System.Windows.Forms.NumericUpDown();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.cmbGecikmeSebebi = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudGecikmeSure)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUcusBilgi
            // 
            this.lblUcusBilgi.AutoSize = true;
            this.lblUcusBilgi.Location = new System.Drawing.Point(281, 49);
            this.lblUcusBilgi.Name = "lblUcusBilgi";
            this.lblUcusBilgi.Size = new System.Drawing.Size(61, 13);
            this.lblUcusBilgi.TabIndex = 0;
            this.lblUcusBilgi.Text = "Ucus Bilgisi";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(120, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Uçuş Seçiniz";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(120, 144);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Gecikme Sebebi Seçiniz";
            // 
            // cmbUcusSecimi
            // 
            this.cmbUcusSecimi.FormattingEnabled = true;
            this.cmbUcusSecimi.Location = new System.Drawing.Point(250, 83);
            this.cmbUcusSecimi.Name = "cmbUcusSecimi";
            this.cmbUcusSecimi.Size = new System.Drawing.Size(121, 21);
            this.cmbUcusSecimi.TabIndex = 3;
            // 
            // nudGecikmeSure
            // 
            this.nudGecikmeSure.Location = new System.Drawing.Point(251, 195);
            this.nudGecikmeSure.Name = "nudGecikmeSure";
            this.nudGecikmeSure.Size = new System.Drawing.Size(120, 20);
            this.nudGecikmeSure.TabIndex = 4;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(267, 252);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(75, 23);
            this.btnKaydet.TabIndex = 5;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click_1);
            // 
            // cmbGecikmeSebebi
            // 
            this.cmbGecikmeSebebi.FormattingEnabled = true;
            this.cmbGecikmeSebebi.Items.AddRange(new object[] {
            "Hava Muhalefeti",
            "Teknik Arıza",
            "Operasyonel Nedenler",
            "Personel Bekleniyor",
            "Pist Kapalı",
            "Yolcu Bekleniyor",
            "Acil Durum"});
            this.cmbGecikmeSebebi.Location = new System.Drawing.Point(250, 141);
            this.cmbGecikmeSebebi.Name = "cmbGecikmeSebebi";
            this.cmbGecikmeSebebi.Size = new System.Drawing.Size(121, 21);
            this.cmbGecikmeSebebi.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(118, 197);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Gecikme Süresi (Dakika)";
            // 
            // DelayForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbGecikmeSebebi);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.nudGecikmeSure);
            this.Controls.Add(this.cmbUcusSecimi);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblUcusBilgi);
            this.Name = "DelayForm";
            this.Text = "DelayForm";
            ((System.ComponentModel.ISupportInitialize)(this.nudGecikmeSure)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            // 1. Kontroller: Kullanıcı seçim yapmış mı?
            if (cmbUcusSecimi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen listeden bir uçuş seçiniz.");
                return;
            }

            if (cmbGecikmeSebebi.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir gecikme sebebi seçiniz.");
                return;
            }

            // 2. Seçilen uçuşu listeden bul
            int index = cmbUcusSecimi.SelectedIndex;
            Flight secilen = tumUcuslar[index];

            // 3. Verileri Güncelle
            secilen.Status = "Gecikmeli";
            secilen.DelayReason = cmbGecikmeSebebi.SelectedItem.ToString();
            secilen.DelayDuration = (int)nudGecikmeSure.Value;

            // 4. Dosyayı Güncelle
            string eskiSatir = hamSatirlar[index];
            string[] eskiParcalar = eskiSatir.Split(',');

            // [0]No, [1]Nereden, [2]Nereye, [3]Tarih, [4]Tip
            string temelKisim = $"{eskiParcalar[0]},{eskiParcalar[1]},{eskiParcalar[2]},{eskiParcalar[3]},{eskiParcalar[4]}";

            // [5]Status, [6]Gate, [7]Reason, [8]Duration
            string yeniSatir = $"{temelKisim},{secilen.Status},{secilen.GateNumber},{secilen.DelayReason},{secilen.DelayDuration}";

            hamSatirlar[index] = yeniSatir;

            // Dosyaya yaz
            File.WriteAllLines(dosyaYolu, hamSatirlar);

            MessageBox.Show("Gecikme kaydedildi!");
            this.Close();
        }

        #endregion

        private System.Windows.Forms.Label lblUcusBilgi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbUcusSecimi;
        private System.Windows.Forms.NumericUpDown nudGecikmeSure;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.ComboBox cmbGecikmeSebebi;
        private Label label1;
    }
}