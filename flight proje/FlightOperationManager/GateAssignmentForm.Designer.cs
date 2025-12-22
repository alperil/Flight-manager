using FlightOperationManager.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace FlightOperationManager
{
    partial class GateAssignmentForm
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
            this.cmbUcusSecimi = new System.Windows.Forms.ComboBox();
            this.txtKapiNo = new System.Windows.Forms.TextBox();
            this.btnKapiAta = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbUcusSecimi
            // 
            this.cmbUcusSecimi.FormattingEnabled = true;
            this.cmbUcusSecimi.Location = new System.Drawing.Point(303, 117);
            this.cmbUcusSecimi.Margin = new System.Windows.Forms.Padding(4);
            this.cmbUcusSecimi.Name = "cmbUcusSecimi";
            this.cmbUcusSecimi.Size = new System.Drawing.Size(160, 24);
            this.cmbUcusSecimi.TabIndex = 0;
            this.cmbUcusSecimi.SelectedIndexChanged += new System.EventHandler(this.cmbUcusSecimi_SelectedIndexChanged);
            // 
            // txtKapiNo
            // 
            this.txtKapiNo.Location = new System.Drawing.Point(303, 219);
            this.txtKapiNo.Margin = new System.Windows.Forms.Padding(4);
            this.txtKapiNo.Name = "txtKapiNo";
            this.txtKapiNo.Size = new System.Drawing.Size(160, 22);
            this.txtKapiNo.TabIndex = 1;
            this.txtKapiNo.TextChanged += new System.EventHandler(this.txtKapiNo_TextChanged);
            // 
            // btnKapiAta
            // 
            this.btnKapiAta.Location = new System.Drawing.Point(333, 302);
            this.btnKapiAta.Margin = new System.Windows.Forms.Padding(4);
            this.btnKapiAta.Name = "btnKapiAta";
            this.btnKapiAta.Size = new System.Drawing.Size(100, 28);
            this.btnKapiAta.TabIndex = 2;
            this.btnKapiAta.Text = "Kaydet";
            this.btnKapiAta.UseVisualStyleBackColor = true;
            this.btnKapiAta.Click += new System.EventHandler(this.btnKapiAta_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(164, 121);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Uçuş Seçiniz";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(164, 223);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Kapı Numarası";
            // 
            // GateAssignmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKapiAta);
            this.Controls.Add(this.txtKapiNo);
            this.Controls.Add(this.cmbUcusSecimi);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "GateAssignmentForm";
            this.Text = "GateAssignmentForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbUcusSecimi;
        private System.Windows.Forms.TextBox txtKapiNo;
        private System.Windows.Forms.Button btnKapiAta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}