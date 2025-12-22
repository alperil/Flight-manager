namespace FlightOperationManager
{
    partial class OperationTrackingForm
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
            this.btnGecikmeAc = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvUcuslar = new System.Windows.Forms.DataGridView();
            this.colUcusNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVarisYeri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGecikmeSüresi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGecikmeSebebi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnKapiAtama = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUcuslar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGecikmeAc
            // 
            this.btnGecikmeAc.Location = new System.Drawing.Point(919, 66);
            this.btnGecikmeAc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGecikmeAc.Name = "btnGecikmeAc";
            this.btnGecikmeAc.Size = new System.Drawing.Size(129, 28);
            this.btnGecikmeAc.TabIndex = 0;
            this.btnGecikmeAc.Text = "Gecikme Ekle";
            this.btnGecikmeAc.UseVisualStyleBackColor = true;
            this.btnGecikmeAc.Click += new System.EventHandler(this.btnGecikmeAc_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(944, 47);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Add Delay";
            this.label1.Click += new System.EventHandler(this.btnGecikmeAc_Click);
            // 
            // dgvUcuslar
            // 
            this.dgvUcuslar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUcuslar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUcusNo,
            this.colVarisYeri,
            this.colGate,
            this.colDurum,
            this.colGecikmeSüresi,
            this.colGecikmeSebebi});
            this.dgvUcuslar.Location = new System.Drawing.Point(16, 15);
            this.dgvUcuslar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvUcuslar.Name = "dgvUcuslar";
            this.dgvUcuslar.RowHeadersWidth = 51;
            this.dgvUcuslar.Size = new System.Drawing.Size(833, 311);
            this.dgvUcuslar.TabIndex = 2;
            this.dgvUcuslar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUcuslar_CellContentClick);
            // 
            // colUcusNo
            // 
            this.colUcusNo.DataPropertyName = "FlightNumber";
            this.colUcusNo.HeaderText = "Uçuş Numarası";
            this.colUcusNo.MinimumWidth = 6;
            this.colUcusNo.Name = "colUcusNo";
            this.colUcusNo.Width = 125;
            // 
            // colVarisYeri
            // 
            this.colVarisYeri.DataPropertyName = "Destination";
            this.colVarisYeri.HeaderText = "Varış Yeri";
            this.colVarisYeri.MinimumWidth = 6;
            this.colVarisYeri.Name = "colVarisYeri";
            this.colVarisYeri.Width = 125;
            // 
            // colGate
            // 
            this.colGate.DataPropertyName = "GateNumber";
            this.colGate.HeaderText = "Kapı";
            this.colGate.MinimumWidth = 6;
            this.colGate.Name = "colGate";
            this.colGate.Width = 125;
            // 
            // colDurum
            // 
            this.colDurum.DataPropertyName = "Status";
            this.colDurum.HeaderText = "Durum";
            this.colDurum.MinimumWidth = 6;
            this.colDurum.Name = "colDurum";
            this.colDurum.Width = 125;
            // 
            // colGecikmeSüresi
            // 
            this.colGecikmeSüresi.DataPropertyName = "DelayDuration";
            this.colGecikmeSüresi.HeaderText = "Gecikme Süresi";
            this.colGecikmeSüresi.MinimumWidth = 6;
            this.colGecikmeSüresi.Name = "colGecikmeSüresi";
            this.colGecikmeSüresi.Width = 125;
            // 
            // colGecikmeSebebi
            // 
            this.colGecikmeSebebi.DataPropertyName = "DelayReason";
            this.colGecikmeSebebi.HeaderText = "Gecikme Sebebi";
            this.colGecikmeSebebi.MinimumWidth = 6;
            this.colGecikmeSebebi.Name = "colGecikmeSebebi";
            this.colGecikmeSebebi.Width = 125;
            // 
            // btnKapiAtama
            // 
            this.btnKapiAtama.Location = new System.Drawing.Point(919, 183);
            this.btnKapiAtama.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnKapiAtama.Name = "btnKapiAtama";
            this.btnKapiAtama.Size = new System.Drawing.Size(129, 28);
            this.btnKapiAtama.TabIndex = 3;
            this.btnKapiAtama.Text = "Kapı Ata";
            this.btnKapiAtama.UseVisualStyleBackColor = true;
            this.btnKapiAtama.Click += new System.EventHandler(this.btnKapiAtama_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(949, 164);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Add Gate";
            // 
            // OperationTrackingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 554);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnKapiAtama);
            this.Controls.Add(this.dgvUcuslar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGecikmeAc);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "OperationTrackingForm";
            this.Text = "OperationTrackingForm";
            this.Load += new System.EventHandler(this.OperationTrackingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUcuslar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGecikmeAc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvUcuslar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUcusNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVarisYeri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGecikmeSüresi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGecikmeSebebi;
        private System.Windows.Forms.Button btnKapiAtama;
        private System.Windows.Forms.Label label2;
    }
}