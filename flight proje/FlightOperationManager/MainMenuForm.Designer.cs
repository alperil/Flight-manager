namespace FlightOperationManager
{
    partial class MainMenuForm
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnFlightManagement = new System.Windows.Forms.Button();
            this.btnCrewManagement = new System.Windows.Forms.Button();
            this.btnOperationTracking = new System.Windows.Forms.Button();
            this.btnReporting = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnFlightManagement
            // 
            this.btnFlightManagement.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnFlightManagement.Location = new System.Drawing.Point(39, 34);
            this.btnFlightManagement.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnFlightManagement.Name = "btnFlightManagement";
            this.btnFlightManagement.Size = new System.Drawing.Size(74, 39);
            this.btnFlightManagement.TabIndex = 0;
            this.btnFlightManagement.Text = "Flight Management";
            this.btnFlightManagement.UseVisualStyleBackColor = false;
            this.btnFlightManagement.Click += new System.EventHandler(this.btnFlightManagement_Click);
            // 
            // btnCrewManagement
            // 
            this.btnCrewManagement.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnCrewManagement.Location = new System.Drawing.Point(39, 90);
            this.btnCrewManagement.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCrewManagement.Name = "btnCrewManagement";
            this.btnCrewManagement.Size = new System.Drawing.Size(75, 38);
            this.btnCrewManagement.TabIndex = 1;
            this.btnCrewManagement.Text = "Crew Management";
            this.btnCrewManagement.UseVisualStyleBackColor = false;
            this.btnCrewManagement.Click += new System.EventHandler(this.btnCrewManagement_Click);
            // 
            // btnOperationTracking
            // 
            this.btnOperationTracking.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnOperationTracking.Location = new System.Drawing.Point(39, 143);
            this.btnOperationTracking.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnOperationTracking.Name = "btnOperationTracking";
            this.btnOperationTracking.Size = new System.Drawing.Size(75, 39);
            this.btnOperationTracking.TabIndex = 2;
            this.btnOperationTracking.Text = "Operation Tracking";
            this.btnOperationTracking.UseVisualStyleBackColor = false;
            this.btnOperationTracking.Click += new System.EventHandler(this.btnOperationTracking_Click);
            // 
            // btnReporting
            // 
            this.btnReporting.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnReporting.Location = new System.Drawing.Point(39, 196);
            this.btnReporting.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnReporting.Name = "btnReporting";
            this.btnReporting.Size = new System.Drawing.Size(75, 37);
            this.btnReporting.TabIndex = 3;
            this.btnReporting.Text = "Reporting / Data";
            this.btnReporting.UseVisualStyleBackColor = false;
            this.btnReporting.Click += new System.EventHandler(this.btnReporting_Click);
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(533, 292);
            this.Controls.Add(this.btnReporting);
            this.Controls.Add(this.btnOperationTracking);
            this.Controls.Add(this.btnCrewManagement);
            this.Controls.Add(this.btnFlightManagement);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "MainMenuForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFlightManagement;
        private System.Windows.Forms.Button btnCrewManagement;
        private System.Windows.Forms.Button btnOperationTracking;
        private System.Windows.Forms.Button btnReporting;
    }
}

