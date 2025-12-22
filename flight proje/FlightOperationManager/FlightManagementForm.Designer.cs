namespace FlightOperationManager
{
    partial class FlightManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ucusekle = new System.Windows.Forms.Button();
            this.ucusedit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.ucusad = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ucusnereden = new System.Windows.Forms.TextBox();
            this.ucusnereye = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ucustarih = new System.Windows.Forms.DateTimePicker();
            this.ucustip = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ucuseklepanel = new System.Windows.Forms.Panel();
            this.ucusekleiptal = new System.Windows.Forms.Button();
            this.ucuseklekaydet = new System.Windows.Forms.Button();
            this.ucuseditpanel = new System.Windows.Forms.Panel();
            this.ucussil = new System.Windows.Forms.Button();
            this.ucusadiedit = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.ucuslar = new System.Windows.Forms.ComboBox();
            this.ucuseditiptal = new System.Windows.Forms.Button();
            this.ucuseditkaydet = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.ucusedittip = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.ucusedittarih = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.ucuseditnereden = new System.Windows.Forms.TextBox();
            this.ucuseditnereye = new System.Windows.Forms.TextBox();
            this.labelDistanceAdd = new System.Windows.Forms.Label();
            this.txtDistanceAdd = new System.Windows.Forms.TextBox();
            this.ucuseklepanel.SuspendLayout();
            this.ucuseditpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ucusekle
            // 
            this.ucusekle.Location = new System.Drawing.Point(37, 38);
            this.ucusekle.Name = "ucusekle";
            this.ucusekle.Size = new System.Drawing.Size(181, 72);
            this.ucusekle.TabIndex = 0;
            this.ucusekle.Text = "Uçuş ekle";
            this.ucusekle.UseVisualStyleBackColor = true;
            this.ucusekle.Click += new System.EventHandler(this.ucusekle_Click);
            // 
            // ucusedit
            // 
            this.ucusedit.Location = new System.Drawing.Point(37, 345);
            this.ucusedit.Name = "ucusedit";
            this.ucusedit.Size = new System.Drawing.Size(181, 72);
            this.ucusedit.TabIndex = 1;
            this.ucusedit.Text = "Uçuş düzenle";
            this.ucusedit.UseVisualStyleBackColor = true;
            this.ucusedit.Click += new System.EventHandler(this.ucusedit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label1.Location = new System.Drawing.Point(111, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(337, 48);
            this.label1.TabIndex = 2;
            this.label1.Text = "Uçuş adını giriniz";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // ucusad
            // 
            this.ucusad.Location = new System.Drawing.Point(118, 83);
            this.ucusad.Name = "ucusad";
            this.ucusad.Size = new System.Drawing.Size(319, 22);
            this.ucusad.TabIndex = 3;
            this.ucusad.TextChanged += new System.EventHandler(this.ucusad_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label2.Location = new System.Drawing.Point(125, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Nereden?";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label3.Location = new System.Drawing.Point(321, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 29);
            this.label3.TabIndex = 5;
            this.label3.Text = "Nereye?";
            // 
            // ucusnereden
            // 
            this.ucusnereden.Location = new System.Drawing.Point(130, 152);
            this.ucusnereden.Name = "ucusnereden";
            this.ucusnereden.Size = new System.Drawing.Size(100, 22);
            this.ucusnereden.TabIndex = 6;
            this.ucusnereden.TextChanged += new System.EventHandler(this.ucusnereden_TextChanged);
            // 
            // ucusnereye
            // 
            this.ucusnereye.Location = new System.Drawing.Point(326, 152);
            this.ucusnereye.Name = "ucusnereye";
            this.ucusnereye.Size = new System.Drawing.Size(100, 22);
            this.ucusnereye.TabIndex = 7;
            this.ucusnereye.TextChanged += new System.EventHandler(this.ucusnereye_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label4.Location = new System.Drawing.Point(209, 177);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 29);
            this.label4.TabIndex = 8;
            this.label4.Text = "Uçuş tarihi";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // ucustarih
            // 
            this.ucustarih.Location = new System.Drawing.Point(214, 210);
            this.ucustarih.Name = "ucustarih";
            this.ucustarih.Size = new System.Drawing.Size(128, 22);
            this.ucustarih.TabIndex = 9;
            this.ucustarih.ValueChanged += new System.EventHandler(this.ucustarih_ValueChanged);
            // 
            // ucustip
            // 
            this.ucustip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ucustip.FormattingEnabled = true;
            this.ucustip.Items.AddRange(new object[] {
            "Özel",
            "Yolcu",
            "Kargo"});
            this.ucustip.Location = new System.Drawing.Point(212, 280);
            this.ucustip.Name = "ucustip";
            this.ucustip.Size = new System.Drawing.Size(121, 24);
            this.ucustip.TabIndex = 10;
            this.ucustip.SelectedIndexChanged += new System.EventHandler(this.ucustip_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label5.Location = new System.Drawing.Point(214, 239);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 29);
            this.label5.TabIndex = 11;
            this.label5.Text = "Uçuş Tipi";
            // 
            // ucuseklepanel
            // 
            this.ucuseklepanel.BackColor = System.Drawing.SystemColors.Control;
            this.ucuseklepanel.Controls.Add(this.ucusekleiptal);
            this.ucuseklepanel.Controls.Add(this.ucuseklekaydet);
            this.ucuseklepanel.Controls.Add(this.label1);
            this.ucuseklepanel.Controls.Add(this.label5);
            this.ucuseklepanel.Controls.Add(this.ucusad);
            this.ucuseklepanel.Controls.Add(this.ucustip);
            this.ucuseklepanel.Controls.Add(this.label2);
            this.ucuseklepanel.Controls.Add(this.ucustarih);
            this.ucuseklepanel.Controls.Add(this.label3);
            this.ucuseklepanel.Controls.Add(this.label4);
            this.ucuseklepanel.Controls.Add(this.ucusnereden);
            this.ucuseklepanel.Controls.Add(this.ucusnereye);
            this.ucuseklepanel.Location = new System.Drawing.Point(288, 38);
            this.ucuseklepanel.Name = "ucuseklepanel";
            this.ucuseklepanel.Size = new System.Drawing.Size(543, 360);
            this.ucuseklepanel.TabIndex = 12;
            this.ucuseklepanel.Visible = false;
            this.ucuseklepanel.Paint += new System.Windows.Forms.PaintEventHandler(this.ucuseklepanel_Paint);
            // 
            // ucusekleiptal
            // 
            this.ucusekleiptal.Location = new System.Drawing.Point(455, 307);
            this.ucusekleiptal.Name = "ucusekleiptal";
            this.ucusekleiptal.Size = new System.Drawing.Size(76, 32);
            this.ucusekleiptal.TabIndex = 13;
            this.ucusekleiptal.Text = "İptal";
            this.ucusekleiptal.UseVisualStyleBackColor = true;
            this.ucusekleiptal.Click += new System.EventHandler(this.ucusekleiptal_Click);
            // 
            // ucuseklekaydet
            // 
            this.ucuseklekaydet.Location = new System.Drawing.Point(365, 307);
            this.ucuseklekaydet.Name = "ucuseklekaydet";
            this.ucuseklekaydet.Size = new System.Drawing.Size(83, 32);
            this.ucuseklekaydet.TabIndex = 12;
            this.ucuseklekaydet.Text = "Kaydet";
            this.ucuseklekaydet.UseVisualStyleBackColor = true;
            this.ucuseklekaydet.Click += new System.EventHandler(this.ucuseklekaydet_Click);
            // 
            // ucuseditpanel
            // 
            this.ucuseditpanel.BackColor = System.Drawing.SystemColors.Control;
            this.ucuseditpanel.Controls.Add(this.ucussil);
            this.ucuseditpanel.Controls.Add(this.ucusadiedit);
            this.ucuseditpanel.Controls.Add(this.label11);
            this.ucuseditpanel.Controls.Add(this.ucuslar);
            this.ucuseditpanel.Controls.Add(this.ucuseditiptal);
            this.ucuseditpanel.Controls.Add(this.ucuseditkaydet);
            this.ucuseditpanel.Controls.Add(this.label6);
            this.ucuseditpanel.Controls.Add(this.label7);
            this.ucuseditpanel.Controls.Add(this.ucusedittip);
            this.ucuseditpanel.Controls.Add(this.label8);
            this.ucuseditpanel.Controls.Add(this.ucusedittarih);
            this.ucuseditpanel.Controls.Add(this.label9);
            this.ucuseditpanel.Controls.Add(this.label10);
            this.ucuseditpanel.Controls.Add(this.ucuseditnereden);
            this.ucuseditpanel.Controls.Add(this.ucuseditnereye);
            this.ucuseditpanel.Location = new System.Drawing.Point(288, 38);
            this.ucuseditpanel.Name = "ucuseditpanel";
            this.ucuseditpanel.Size = new System.Drawing.Size(543, 360);
            this.ucuseditpanel.TabIndex = 13;
            this.ucuseditpanel.Visible = false;
            this.ucuseditpanel.Paint += new System.Windows.Forms.PaintEventHandler(this.ucuseditpanel_Paint);
            // 
            // ucussil
            // 
            this.ucussil.ForeColor = System.Drawing.Color.Red;
            this.ucussil.Location = new System.Drawing.Point(44, 315);
            this.ucussil.Name = "ucussil";
            this.ucussil.Size = new System.Drawing.Size(100, 33);
            this.ucussil.TabIndex = 17;
            this.ucussil.Text = "Uçuşu sil";
            this.ucussil.UseVisualStyleBackColor = true;
            this.ucussil.Click += new System.EventHandler(this.ucussil_Click);
            // 
            // ucusadiedit
            // 
            this.ucusadiedit.Location = new System.Drawing.Point(226, 152);
            this.ucusadiedit.Name = "ucusadiedit";
            this.ucusadiedit.Size = new System.Drawing.Size(100, 22);
            this.ucusadiedit.TabIndex = 16;
            this.ucusadiedit.TextChanged += new System.EventHandler(this.ucusadiedit_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label11.Location = new System.Drawing.Point(221, 119);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(112, 29);
            this.label11.TabIndex = 15;
            this.label11.Text = "Uçuş adı";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // ucuslar
            // 
            this.ucuslar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ucuslar.FormattingEnabled = true;
            this.ucuslar.Location = new System.Drawing.Point(149, 53);
            this.ucuslar.Name = "ucuslar";
            this.ucuslar.Size = new System.Drawing.Size(247, 24);
            this.ucuslar.TabIndex = 14;
            this.ucuslar.SelectedIndexChanged += new System.EventHandler(this.ucuslar_SelectedIndexChanged);
            // 
            // ucuseditiptal
            // 
            this.ucuseditiptal.Location = new System.Drawing.Point(455, 307);
            this.ucuseditiptal.Name = "ucuseditiptal";
            this.ucuseditiptal.Size = new System.Drawing.Size(76, 32);
            this.ucuseditiptal.TabIndex = 13;
            this.ucuseditiptal.Text = "İptal";
            this.ucuseditiptal.UseVisualStyleBackColor = true;
            this.ucuseditiptal.Click += new System.EventHandler(this.ucuseditiptal_Click);
            // 
            // ucuseditkaydet
            // 
            this.ucuseditkaydet.Location = new System.Drawing.Point(365, 307);
            this.ucuseditkaydet.Name = "ucuseditkaydet";
            this.ucuseditkaydet.Size = new System.Drawing.Size(83, 32);
            this.ucuseditkaydet.TabIndex = 12;
            this.ucuseditkaydet.Text = "Kaydet";
            this.ucuseditkaydet.UseVisualStyleBackColor = true;
            this.ucuseditkaydet.Click += new System.EventHandler(this.ucuseditkaydet_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label6.Location = new System.Drawing.Point(141, 2);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(255, 48);
            this.label6.TabIndex = 2;
            this.label6.Text = "Uçuş seçiniz";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label7.Location = new System.Drawing.Point(214, 239);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 29);
            this.label7.TabIndex = 11;
            this.label7.Text = "Uçuş Tipi";
            // 
            // ucusedittip
            // 
            this.ucusedittip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ucusedittip.FormattingEnabled = true;
            this.ucusedittip.Items.AddRange(new object[] {
            "Özel",
            "Yolcu",
            "Kargo"});
            this.ucusedittip.Location = new System.Drawing.Point(212, 280);
            this.ucusedittip.Name = "ucusedittip";
            this.ucusedittip.Size = new System.Drawing.Size(121, 24);
            this.ucusedittip.TabIndex = 10;
            this.ucusedittip.SelectedIndexChanged += new System.EventHandler(this.ucusedittip_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label8.Location = new System.Drawing.Point(39, 119);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 29);
            this.label8.TabIndex = 4;
            this.label8.Text = "Nereden?";
            // 
            // ucusedittarih
            // 
            this.ucusedittarih.Location = new System.Drawing.Point(214, 210);
            this.ucusedittarih.Name = "ucusedittarih";
            this.ucusedittarih.Size = new System.Drawing.Size(128, 22);
            this.ucusedittarih.TabIndex = 9;
            this.ucusedittarih.ValueChanged += new System.EventHandler(this.ucusedittarih_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label9.Location = new System.Drawing.Point(403, 119);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(108, 29);
            this.label9.TabIndex = 5;
            this.label9.Text = "Nereye?";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label10.Location = new System.Drawing.Point(209, 177);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(133, 29);
            this.label10.TabIndex = 8;
            this.label10.Text = "Uçuş tarihi";
            // 
            // ucuseditnereden
            // 
            this.ucuseditnereden.Location = new System.Drawing.Point(44, 152);
            this.ucuseditnereden.Name = "ucuseditnereden";
            this.ucuseditnereden.Size = new System.Drawing.Size(100, 22);
            this.ucuseditnereden.TabIndex = 6;
            this.ucuseditnereden.TextChanged += new System.EventHandler(this.ucuseditnereden_TextChanged);
            // 
            // ucuseditnereye
            // 
            this.ucuseditnereye.Location = new System.Drawing.Point(408, 152);
            this.ucuseditnereye.Name = "ucuseditnereye";
            this.ucuseditnereye.Size = new System.Drawing.Size(100, 22);
            this.ucuseditnereye.TabIndex = 7;
            this.ucuseditnereye.TextChanged += new System.EventHandler(this.ucuseditnereye_TextChanged);
            // 
            // labelDistanceAdd
            // 
            this.labelDistanceAdd.AutoSize = true;
            this.labelDistanceAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelDistanceAdd.Location = new System.Drawing.Point(60, 144);
            this.labelDistanceAdd.Name = "labelDistanceAdd";
            this.labelDistanceAdd.Size = new System.Drawing.Size(140, 29);
            this.labelDistanceAdd.TabIndex = 14;
            this.labelDistanceAdd.Text = "Mesafe(km)";
            this.labelDistanceAdd.Visible = false;
            // 
            // txtDistanceAdd
            // 
            this.txtDistanceAdd.Location = new System.Drawing.Point(65, 176);
            this.txtDistanceAdd.Name = "txtDistanceAdd";
            this.txtDistanceAdd.Size = new System.Drawing.Size(135, 22);
            this.txtDistanceAdd.TabIndex = 15;
            this.txtDistanceAdd.Visible = false;
            this.txtDistanceAdd.WordWrap = false;
            this.txtDistanceAdd.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // FlightManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 450);
            this.Controls.Add(this.txtDistanceAdd);
            this.Controls.Add(this.labelDistanceAdd);
            this.Controls.Add(this.ucuseditpanel);
            this.Controls.Add(this.ucuseklepanel);
            this.Controls.Add(this.ucusedit);
            this.Controls.Add(this.ucusekle);
            this.Name = "FlightManagementForm";
            this.Text = "FlightManagementForm";
            this.ucuseklepanel.ResumeLayout(false);
            this.ucuseklepanel.PerformLayout();
            this.ucuseditpanel.ResumeLayout(false);
            this.ucuseditpanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ucusekle;
        private System.Windows.Forms.Button ucusedit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ucusad;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox ucusnereden;
        private System.Windows.Forms.TextBox ucusnereye;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker ucustarih;
        private System.Windows.Forms.ComboBox ucustip;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel ucuseklepanel;
        private System.Windows.Forms.Button ucuseklekaydet;
        private System.Windows.Forms.Button ucusekleiptal;
        private System.Windows.Forms.Panel ucuseditpanel;
        private System.Windows.Forms.Button ucuseditiptal;
        private System.Windows.Forms.Button ucuseditkaydet;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox ucusedittip;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker ucusedittarih;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox ucuseditnereden;
        private System.Windows.Forms.TextBox ucuseditnereye;
        private System.Windows.Forms.ComboBox ucuslar;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox ucusadiedit;
        private System.Windows.Forms.Button ucussil;
        private System.Windows.Forms.Label labelDistanceAdd;
        private System.Windows.Forms.TextBox txtDistanceAdd;
    }
}