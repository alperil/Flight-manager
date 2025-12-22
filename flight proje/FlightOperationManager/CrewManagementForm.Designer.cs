namespace FlightOperationManager
{
    partial class CrewManagementForm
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
            this.butonMurettebatEkle = new System.Windows.Forms.Button();
            this.butonMurettebatAta = new System.Windows.Forms.Button();
            this.panelAddCrew = new System.Windows.Forms.Panel();
            this.crewName = new System.Windows.Forms.Label();
            this.crewNameBox = new System.Windows.Forms.TextBox();
            this.crewSurname = new System.Windows.Forms.Label();
            this.crewSurnameBox = new System.Windows.Forms.TextBox();
            this.crewRole = new System.Windows.Forms.Label();
            this.crewRoleBox = new System.Windows.Forms.TextBox();
            this.crewAddButton = new System.Windows.Forms.Button();
            this.crewIDBox = new System.Windows.Forms.TextBox();
            this.crewID = new System.Windows.Forms.Label();
            this.panelAssignCrew = new System.Windows.Forms.Panel();
            this.assignCrewButton = new System.Windows.Forms.Button();
            this.selectCrewComboBox = new System.Windows.Forms.ComboBox();
            this.selectCrew = new System.Windows.Forms.Label();
            this.selectFlightComboBox = new System.Windows.Forms.ComboBox();
            this.selectFlight = new System.Windows.Forms.Label();
            this.editCrewButton = new System.Windows.Forms.Button();
            this.panelEditCrew = new System.Windows.Forms.Panel();
            this.deleteAssignmentButton = new System.Windows.Forms.Button();
            this.flightSelectEdit = new System.Windows.Forms.Label();
            this.assignedFlightsComboBox = new System.Windows.Forms.ComboBox();
            this.deleteCrewButton = new System.Windows.Forms.Button();
            this.saveCrewButton = new System.Windows.Forms.Button();
            this.editIDTextBox = new System.Windows.Forms.TextBox();
            this.crewIDEdit = new System.Windows.Forms.Label();
            this.editRoleTextBox = new System.Windows.Forms.TextBox();
            this.crewRoleEdit = new System.Windows.Forms.Label();
            this.editSurnameTextBox = new System.Windows.Forms.TextBox();
            this.crewSurnameEdit = new System.Windows.Forms.Label();
            this.editNameTextBox = new System.Windows.Forms.TextBox();
            this.crewNameEdit = new System.Windows.Forms.Label();
            this.editCrewComboBox = new System.Windows.Forms.ComboBox();
            this.crewSelectEdit = new System.Windows.Forms.Label();
            this.panelAddCrew.SuspendLayout();
            this.panelAssignCrew.SuspendLayout();
            this.panelEditCrew.SuspendLayout();
            this.SuspendLayout();
            // 
            // butonMurettebatEkle
            // 
            this.butonMurettebatEkle.Location = new System.Drawing.Point(52, 54);
            this.butonMurettebatEkle.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butonMurettebatEkle.Name = "butonMurettebatEkle";
            this.butonMurettebatEkle.Size = new System.Drawing.Size(125, 58);
            this.butonMurettebatEkle.TabIndex = 0;
            this.butonMurettebatEkle.Text = "Mürettebat Ekle";
            this.butonMurettebatEkle.UseVisualStyleBackColor = true;
            this.butonMurettebatEkle.Click += new System.EventHandler(this.button1_Click);
            // 
            // butonMurettebatAta
            // 
            this.butonMurettebatAta.Location = new System.Drawing.Point(52, 206);
            this.butonMurettebatAta.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.butonMurettebatAta.Name = "butonMurettebatAta";
            this.butonMurettebatAta.Size = new System.Drawing.Size(125, 61);
            this.butonMurettebatAta.TabIndex = 1;
            this.butonMurettebatAta.Text = "Mürettebat Ata";
            this.butonMurettebatAta.UseVisualStyleBackColor = true;
            this.butonMurettebatAta.Click += new System.EventHandler(this.butonMurettebatAta_Click);
            // 
            // panelAddCrew
            // 
            this.panelAddCrew.Controls.Add(this.crewName);
            this.panelAddCrew.Controls.Add(this.crewNameBox);
            this.panelAddCrew.Controls.Add(this.crewSurname);
            this.panelAddCrew.Controls.Add(this.crewSurnameBox);
            this.panelAddCrew.Controls.Add(this.crewRole);
            this.panelAddCrew.Controls.Add(this.crewRoleBox);
            this.panelAddCrew.Controls.Add(this.crewAddButton);
            this.panelAddCrew.Controls.Add(this.crewIDBox);
            this.panelAddCrew.Controls.Add(this.crewID);
            this.panelAddCrew.Location = new System.Drawing.Point(209, 26);
            this.panelAddCrew.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelAddCrew.Name = "panelAddCrew";
            this.panelAddCrew.Size = new System.Drawing.Size(382, 330);
            this.panelAddCrew.TabIndex = 2;
            this.panelAddCrew.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAddCrew_Paint);
            // 
            // crewName
            // 
            this.crewName.AutoSize = true;
            this.crewName.Location = new System.Drawing.Point(28, 18);
            this.crewName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewName.Name = "crewName";
            this.crewName.Size = new System.Drawing.Size(25, 13);
            this.crewName.TabIndex = 0;
            this.crewName.Text = "İsim";
            // 
            // crewNameBox
            // 
            this.crewNameBox.Location = new System.Drawing.Point(67, 15);
            this.crewNameBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.crewNameBox.Name = "crewNameBox";
            this.crewNameBox.Size = new System.Drawing.Size(56, 20);
            this.crewNameBox.TabIndex = 1;
            this.crewNameBox.TextChanged += new System.EventHandler(this.crewNameBox_TextChanged);
            // 
            // crewSurname
            // 
            this.crewSurname.AutoSize = true;
            this.crewSurname.Location = new System.Drawing.Point(170, 20);
            this.crewSurname.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewSurname.Name = "crewSurname";
            this.crewSurname.Size = new System.Drawing.Size(42, 13);
            this.crewSurname.TabIndex = 2;
            this.crewSurname.Text = "Soyisim";
            // 
            // crewSurnameBox
            // 
            this.crewSurnameBox.Location = new System.Drawing.Point(218, 18);
            this.crewSurnameBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.crewSurnameBox.Name = "crewSurnameBox";
            this.crewSurnameBox.Size = new System.Drawing.Size(60, 20);
            this.crewSurnameBox.TabIndex = 3;
            // 
            // crewRole
            // 
            this.crewRole.AutoSize = true;
            this.crewRole.Location = new System.Drawing.Point(28, 63);
            this.crewRole.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewRole.Name = "crewRole";
            this.crewRole.Size = new System.Drawing.Size(23, 13);
            this.crewRole.TabIndex = 4;
            this.crewRole.Text = "Rol";
            // 
            // crewRoleBox
            // 
            this.crewRoleBox.Location = new System.Drawing.Point(67, 58);
            this.crewRoleBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.crewRoleBox.Name = "crewRoleBox";
            this.crewRoleBox.Size = new System.Drawing.Size(56, 20);
            this.crewRoleBox.TabIndex = 5;
            // 
            // crewAddButton
            // 
            this.crewAddButton.Location = new System.Drawing.Point(134, 88);
            this.crewAddButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.crewAddButton.Name = "crewAddButton";
            this.crewAddButton.Size = new System.Drawing.Size(77, 39);
            this.crewAddButton.TabIndex = 8;
            this.crewAddButton.Text = "Kaydet";
            this.crewAddButton.UseVisualStyleBackColor = true;
            this.crewAddButton.Click += new System.EventHandler(this.crewAddButton_Click);
            // 
            // crewIDBox
            // 
            this.crewIDBox.Location = new System.Drawing.Point(218, 58);
            this.crewIDBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.crewIDBox.Name = "crewIDBox";
            this.crewIDBox.Size = new System.Drawing.Size(60, 20);
            this.crewIDBox.TabIndex = 7;
            // 
            // crewID
            // 
            this.crewID.AutoSize = true;
            this.crewID.Location = new System.Drawing.Point(185, 63);
            this.crewID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewID.Name = "crewID";
            this.crewID.Size = new System.Drawing.Size(18, 13);
            this.crewID.TabIndex = 6;
            this.crewID.Text = "ID";
            // 
            // panelAssignCrew
            // 
            this.panelAssignCrew.Controls.Add(this.assignCrewButton);
            this.panelAssignCrew.Controls.Add(this.selectCrewComboBox);
            this.panelAssignCrew.Controls.Add(this.selectCrew);
            this.panelAssignCrew.Controls.Add(this.selectFlightComboBox);
            this.panelAssignCrew.Controls.Add(this.selectFlight);
            this.panelAssignCrew.Location = new System.Drawing.Point(212, 26);
            this.panelAssignCrew.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelAssignCrew.Name = "panelAssignCrew";
            this.panelAssignCrew.Size = new System.Drawing.Size(380, 301);
            this.panelAssignCrew.TabIndex = 0;
            this.panelAssignCrew.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAssignCrew_Paint);
            // 
            // assignCrewButton
            // 
            this.assignCrewButton.Location = new System.Drawing.Point(118, 90);
            this.assignCrewButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.assignCrewButton.Name = "assignCrewButton";
            this.assignCrewButton.Size = new System.Drawing.Size(74, 40);
            this.assignCrewButton.TabIndex = 4;
            this.assignCrewButton.Text = "Ata";
            this.assignCrewButton.UseVisualStyleBackColor = true;
            this.assignCrewButton.Click += new System.EventHandler(this.assignCrewButton_Click);
            // 
            // selectCrewComboBox
            // 
            this.selectCrewComboBox.FormattingEnabled = true;
            this.selectCrewComboBox.Location = new System.Drawing.Point(114, 46);
            this.selectCrewComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.selectCrewComboBox.Name = "selectCrewComboBox";
            this.selectCrewComboBox.Size = new System.Drawing.Size(183, 21);
            this.selectCrewComboBox.TabIndex = 3;
            // 
            // selectCrew
            // 
            this.selectCrew.AutoSize = true;
            this.selectCrew.Location = new System.Drawing.Point(31, 48);
            this.selectCrew.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.selectCrew.Name = "selectCrew";
            this.selectCrew.Size = new System.Drawing.Size(78, 13);
            this.selectCrew.TabIndex = 2;
            this.selectCrew.Text = "Mürettebat seç";
            // 
            // selectFlightComboBox
            // 
            this.selectFlightComboBox.FormattingEnabled = true;
            this.selectFlightComboBox.Location = new System.Drawing.Point(114, 13);
            this.selectFlightComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.selectFlightComboBox.Name = "selectFlightComboBox";
            this.selectFlightComboBox.Size = new System.Drawing.Size(183, 21);
            this.selectFlightComboBox.TabIndex = 1;
            // 
            // selectFlight
            // 
            this.selectFlight.AutoSize = true;
            this.selectFlight.Location = new System.Drawing.Point(28, 15);
            this.selectFlight.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.selectFlight.Name = "selectFlight";
            this.selectFlight.Size = new System.Drawing.Size(52, 13);
            this.selectFlight.TabIndex = 0;
            this.selectFlight.Text = "Uçuş seç";
            // 
            // editCrewButton
            // 
            this.editCrewButton.Location = new System.Drawing.Point(52, 132);
            this.editCrewButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.editCrewButton.Name = "editCrewButton";
            this.editCrewButton.Size = new System.Drawing.Size(125, 57);
            this.editCrewButton.TabIndex = 3;
            this.editCrewButton.Text = "Mürettebat Düzenle";
            this.editCrewButton.UseVisualStyleBackColor = true;
            this.editCrewButton.Click += new System.EventHandler(this.editCrewButton_Click);
            // 
            // panelEditCrew
            // 
            this.panelEditCrew.Controls.Add(this.deleteAssignmentButton);
            this.panelEditCrew.Controls.Add(this.flightSelectEdit);
            this.panelEditCrew.Controls.Add(this.assignedFlightsComboBox);
            this.panelEditCrew.Controls.Add(this.deleteCrewButton);
            this.panelEditCrew.Controls.Add(this.saveCrewButton);
            this.panelEditCrew.Controls.Add(this.editIDTextBox);
            this.panelEditCrew.Controls.Add(this.crewIDEdit);
            this.panelEditCrew.Controls.Add(this.editRoleTextBox);
            this.panelEditCrew.Controls.Add(this.crewRoleEdit);
            this.panelEditCrew.Controls.Add(this.editSurnameTextBox);
            this.panelEditCrew.Controls.Add(this.crewSurnameEdit);
            this.panelEditCrew.Controls.Add(this.editNameTextBox);
            this.panelEditCrew.Controls.Add(this.crewNameEdit);
            this.panelEditCrew.Controls.Add(this.editCrewComboBox);
            this.panelEditCrew.Controls.Add(this.crewSelectEdit);
            this.panelEditCrew.Location = new System.Drawing.Point(209, 26);
            this.panelEditCrew.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelEditCrew.Name = "panelEditCrew";
            this.panelEditCrew.Size = new System.Drawing.Size(382, 233);
            this.panelEditCrew.TabIndex = 4;
            // 
            // deleteAssignmentButton
            // 
            this.deleteAssignmentButton.Location = new System.Drawing.Point(244, 184);
            this.deleteAssignmentButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.deleteAssignmentButton.Name = "deleteAssignmentButton";
            this.deleteAssignmentButton.Size = new System.Drawing.Size(91, 19);
            this.deleteAssignmentButton.TabIndex = 14;
            this.deleteAssignmentButton.Text = "Atamayı Sil";
            this.deleteAssignmentButton.UseVisualStyleBackColor = true;
            this.deleteAssignmentButton.Click += new System.EventHandler(this.deleteAssignmentButton_Click);
            // 
            // flightSelectEdit
            // 
            this.flightSelectEdit.AutoSize = true;
            this.flightSelectEdit.Location = new System.Drawing.Point(30, 186);
            this.flightSelectEdit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.flightSelectEdit.Name = "flightSelectEdit";
            this.flightSelectEdit.Size = new System.Drawing.Size(52, 13);
            this.flightSelectEdit.TabIndex = 13;
            this.flightSelectEdit.Text = "Uçuş seç";
            // 
            // assignedFlightsComboBox
            // 
            this.assignedFlightsComboBox.FormattingEnabled = true;
            this.assignedFlightsComboBox.Location = new System.Drawing.Point(87, 184);
            this.assignedFlightsComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.assignedFlightsComboBox.Name = "assignedFlightsComboBox";
            this.assignedFlightsComboBox.Size = new System.Drawing.Size(146, 21);
            this.assignedFlightsComboBox.TabIndex = 12;
            this.assignedFlightsComboBox.SelectedIndexChanged += new System.EventHandler(this.assignedFlightsComboBox_SelectedIndexChanged);
            // 
            // deleteCrewButton
            // 
            this.deleteCrewButton.Location = new System.Drawing.Point(205, 123);
            this.deleteCrewButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.deleteCrewButton.Name = "deleteCrewButton";
            this.deleteCrewButton.Size = new System.Drawing.Size(93, 24);
            this.deleteCrewButton.TabIndex = 11;
            this.deleteCrewButton.Text = "Mürettebatı Sil";
            this.deleteCrewButton.UseVisualStyleBackColor = true;
            this.deleteCrewButton.Click += new System.EventHandler(this.deleteCrewButton_Click);
            // 
            // saveCrewButton
            // 
            this.saveCrewButton.Location = new System.Drawing.Point(116, 123);
            this.saveCrewButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.saveCrewButton.Name = "saveCrewButton";
            this.saveCrewButton.Size = new System.Drawing.Size(66, 24);
            this.saveCrewButton.TabIndex = 10;
            this.saveCrewButton.Text = "Kaydet";
            this.saveCrewButton.UseVisualStyleBackColor = true;
            this.saveCrewButton.Click += new System.EventHandler(this.saveCrewButton_Click);
            // 
            // editIDTextBox
            // 
            this.editIDTextBox.Location = new System.Drawing.Point(241, 90);
            this.editIDTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.editIDTextBox.Name = "editIDTextBox";
            this.editIDTextBox.Size = new System.Drawing.Size(76, 20);
            this.editIDTextBox.TabIndex = 9;
            // 
            // crewIDEdit
            // 
            this.crewIDEdit.AutoSize = true;
            this.crewIDEdit.Location = new System.Drawing.Point(188, 93);
            this.crewIDEdit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewIDEdit.Name = "crewIDEdit";
            this.crewIDEdit.Size = new System.Drawing.Size(18, 13);
            this.crewIDEdit.TabIndex = 8;
            this.crewIDEdit.Text = "ID";
            // 
            // editRoleTextBox
            // 
            this.editRoleTextBox.Location = new System.Drawing.Point(87, 90);
            this.editRoleTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.editRoleTextBox.Name = "editRoleTextBox";
            this.editRoleTextBox.Size = new System.Drawing.Size(76, 20);
            this.editRoleTextBox.TabIndex = 7;
            // 
            // crewRoleEdit
            // 
            this.crewRoleEdit.AutoSize = true;
            this.crewRoleEdit.Location = new System.Drawing.Point(30, 93);
            this.crewRoleEdit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewRoleEdit.Name = "crewRoleEdit";
            this.crewRoleEdit.Size = new System.Drawing.Size(23, 13);
            this.crewRoleEdit.TabIndex = 6;
            this.crewRoleEdit.Text = "Rol";
            // 
            // editSurnameTextBox
            // 
            this.editSurnameTextBox.Location = new System.Drawing.Point(244, 54);
            this.editSurnameTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.editSurnameTextBox.Name = "editSurnameTextBox";
            this.editSurnameTextBox.Size = new System.Drawing.Size(76, 20);
            this.editSurnameTextBox.TabIndex = 5;
            // 
            // crewSurnameEdit
            // 
            this.crewSurnameEdit.AutoSize = true;
            this.crewSurnameEdit.Location = new System.Drawing.Point(188, 58);
            this.crewSurnameEdit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewSurnameEdit.Name = "crewSurnameEdit";
            this.crewSurnameEdit.Size = new System.Drawing.Size(42, 13);
            this.crewSurnameEdit.TabIndex = 4;
            this.crewSurnameEdit.Text = "Soyisim";
            // 
            // editNameTextBox
            // 
            this.editNameTextBox.Location = new System.Drawing.Point(87, 54);
            this.editNameTextBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.editNameTextBox.Name = "editNameTextBox";
            this.editNameTextBox.Size = new System.Drawing.Size(76, 20);
            this.editNameTextBox.TabIndex = 3;
            // 
            // crewNameEdit
            // 
            this.crewNameEdit.AutoSize = true;
            this.crewNameEdit.Location = new System.Drawing.Point(30, 54);
            this.crewNameEdit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewNameEdit.Name = "crewNameEdit";
            this.crewNameEdit.Size = new System.Drawing.Size(25, 13);
            this.crewNameEdit.TabIndex = 2;
            this.crewNameEdit.Text = "İsim";
            // 
            // editCrewComboBox
            // 
            this.editCrewComboBox.FormattingEnabled = true;
            this.editCrewComboBox.Location = new System.Drawing.Point(87, 20);
            this.editCrewComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.editCrewComboBox.Name = "editCrewComboBox";
            this.editCrewComboBox.Size = new System.Drawing.Size(146, 21);
            this.editCrewComboBox.TabIndex = 1;
            this.editCrewComboBox.SelectedIndexChanged += new System.EventHandler(this.editCrewComboBox_SelectedIndexChanged);
            // 
            // crewSelectEdit
            // 
            this.crewSelectEdit.AutoSize = true;
            this.crewSelectEdit.Location = new System.Drawing.Point(11, 22);
            this.crewSelectEdit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.crewSelectEdit.Name = "crewSelectEdit";
            this.crewSelectEdit.Size = new System.Drawing.Size(78, 13);
            this.crewSelectEdit.TabIndex = 0;
            this.crewSelectEdit.Text = "Mürettebat seç";
            // 
            // CrewManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.panelEditCrew);
            this.Controls.Add(this.editCrewButton);
            this.Controls.Add(this.panelAssignCrew);
            this.Controls.Add(this.panelAddCrew);
            this.Controls.Add(this.butonMurettebatAta);
            this.Controls.Add(this.butonMurettebatEkle);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "CrewManagementForm";
            this.Text = "CrewManagementForm";
            this.Load += new System.EventHandler(this.CrewManagementForm_Load);
            this.panelAddCrew.ResumeLayout(false);
            this.panelAddCrew.PerformLayout();
            this.panelAssignCrew.ResumeLayout(false);
            this.panelAssignCrew.PerformLayout();
            this.panelEditCrew.ResumeLayout(false);
            this.panelEditCrew.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button butonMurettebatEkle;
        private System.Windows.Forms.Button butonMurettebatAta;
        private System.Windows.Forms.Panel panelAddCrew;
        private System.Windows.Forms.Panel panelAssignCrew;
        private System.Windows.Forms.Label crewName;
        private System.Windows.Forms.Label crewRole;
        private System.Windows.Forms.TextBox crewSurnameBox;
        private System.Windows.Forms.Label crewSurname;
        private System.Windows.Forms.TextBox crewNameBox;
        private System.Windows.Forms.Button crewAddButton;
        private System.Windows.Forms.TextBox crewIDBox;
        private System.Windows.Forms.Label crewID;
        private System.Windows.Forms.TextBox crewRoleBox;
        private System.Windows.Forms.Label selectFlight;
        private System.Windows.Forms.Button assignCrewButton;
        private System.Windows.Forms.ComboBox selectCrewComboBox;
        private System.Windows.Forms.Label selectCrew;
        private System.Windows.Forms.ComboBox selectFlightComboBox;
        private System.Windows.Forms.Button editCrewButton;
        private System.Windows.Forms.Panel panelEditCrew;
        private System.Windows.Forms.TextBox editNameTextBox;
        private System.Windows.Forms.Label crewNameEdit;
        private System.Windows.Forms.ComboBox editCrewComboBox;
        private System.Windows.Forms.Label crewSelectEdit;
        private System.Windows.Forms.Label crewRoleEdit;
        private System.Windows.Forms.TextBox editSurnameTextBox;
        private System.Windows.Forms.Label crewSurnameEdit;
        private System.Windows.Forms.TextBox editRoleTextBox;
        private System.Windows.Forms.ComboBox assignedFlightsComboBox;
        private System.Windows.Forms.Button deleteCrewButton;
        private System.Windows.Forms.Button saveCrewButton;
        private System.Windows.Forms.TextBox editIDTextBox;
        private System.Windows.Forms.Label crewIDEdit;
        private System.Windows.Forms.Button deleteAssignmentButton;
        private System.Windows.Forms.Label flightSelectEdit;
    }
}