using System;

namespace FlightOperationManager
{
    partial class ReportingForm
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
            this.btnFuelReport = new System.Windows.Forms.Button();
            this.btnRiskyReport = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnFuelReport
            // 
            this.btnFuelReport.Location = new System.Drawing.Point(55, 56);
            this.btnFuelReport.Name = "btnFuelReport";
            this.btnFuelReport.Size = new System.Drawing.Size(112, 64);
            this.btnFuelReport.TabIndex = 0;
            this.btnFuelReport.Text = "Yakıt Hesaplama Raporu";
            this.btnFuelReport.UseVisualStyleBackColor = true;
            // Event aboneliği gerçek metota yönlendirildi
            this.btnFuelReport.Click += new System.EventHandler(this.YaktHesaplamaRaporu_Click);
            // 
            // btnRiskyReport
            // 
            this.btnRiskyReport.Location = new System.Drawing.Point(55, 174);
            this.btnRiskyReport.Name = "btnRiskyReport";
            this.btnRiskyReport.Size = new System.Drawing.Size(112, 72);
            this.btnRiskyReport.TabIndex = 1;
            this.btnRiskyReport.Text = "Riskli Uçuşlar Raporu";
            this.btnRiskyReport.UseVisualStyleBackColor = true;
            // Event aboneliği gerçek metota yönlendirildi
            this.btnRiskyReport.Click += new System.EventHandler(this.RiskliUcuslarRaporu_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(270, 74);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 2;
            // 
            // ReportingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnRiskyReport);
            this.Controls.Add(this.btnFuelReport);
            this.Name = "ReportingForm";
            this.Text = "ReportingForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFuelReport;
        private System.Windows.Forms.Button btnRiskyReport;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
