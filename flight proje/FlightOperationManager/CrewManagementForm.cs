using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlightOperationManager
{
    public partial class CrewManagementForm : Form

    {
        List<string> flightLines = new List<string>();
        List<string> crewLines = new List<string>();

        string dataFolder;
        string flightsFilePath;
        string crewFilePath;
        string assignedCrewsFilePath;
        public CrewManagementForm()
        {
            InitializeComponent();
            panelAddCrew.Visible = false;
            panelAssignCrew.Visible = false;
            panelEditCrew.Visible = false;


            dataFolder = Path.Combine(Application.StartupPath, "Data");
            Directory.CreateDirectory(dataFolder);
            flightsFilePath = Path.Combine(dataFolder, "Ucusdata.txt");
            crewFilePath = Path.Combine(dataFolder, "crewlist.txt");
            assignedCrewsFilePath = Path.Combine(dataFolder, "assignedcrews.txt");



        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            panelAddCrew.Visible = true;
            panelAssignCrew.Visible = false;
            panelEditCrew.Visible = false;
        }

        private void CrewManagementForm_Load(object sender, EventArgs e)
        {
            if (File.Exists(flightsFilePath))
            {
                flightLines = File.ReadAllLines(flightsFilePath).ToList();
                var flightNames = flightLines.Select(line => line.Split(',')[0]).ToList();
                selectFlightComboBox.DataSource = flightNames;
            }

            if (File.Exists(crewFilePath))
            {
                ReloadCrewData();
            }

        }

        private void ReloadCrewData()         {
            if (!File.Exists(crewFilePath))
            {
                return;
            }

            crewLines = File.ReadAllLines(crewFilePath).ToList();
            var crewDisplay = crewLines.Select(line =>
            {
                var parts = line.Split(',');
                return $"{parts[1]} {parts[2]} ({parts[3]}) - ID: {parts[0]}";
            }).ToList();

            selectCrewComboBox.DataSource = null;
            editCrewComboBox.DataSource = null;

            selectCrewComboBox.DataSource = new List<string>(crewDisplay);
            editCrewComboBox.DataSource = new List<string>(crewDisplay);
        }

        private void butonMurettebatAta_Click(object sender, EventArgs e)
        {
            panelAssignCrew.Visible = true;
            panelAddCrew.Visible = false;
            panelEditCrew.Visible = false;

            ReloadCrewData();
        }

        private void panelAddCrew_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelAssignCrew_Paint(object sender, PaintEventArgs e)
        {

        }

        private void crewNameBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void crewAddButton_Click(object sender, EventArgs e)
        {
            if (crewNameBox.Text == "" || crewSurnameBox.Text == "" || crewRoleBox.Text == "" || crewIDBox.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string dataFolder = Path.Combine(Application.StartupPath, "Data");
            Directory.CreateDirectory(dataFolder);

            string filePath = Path.Combine(dataFolder, "crewlist.txt");

            if (File.Exists(filePath))
            {
                var lines = File.ReadAllLines(filePath);

                bool idExists = lines.Any(line =>
                 {
                     var parts = line.Split(',');
                     return parts.Length > 0 && parts[0] == crewIDBox.Text.Trim();
                 });

                if (idExists)
                {
                    MessageBox.Show("Bu ID zaten mevcut. Lütfen farklı bir ID girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            string newLine = $"{crewIDBox.Text},{crewNameBox.Text},{crewSurnameBox.Text},{crewRoleBox.Text}";
            File.AppendAllLines(filePath, new[] { newLine });
            MessageBox.Show("Mürettebat başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            crewIDBox.Clear();
            crewNameBox.Clear();
            crewSurnameBox.Clear();
            crewRoleBox.Clear();
            crewIDBox.Clear();

            ReloadCrewData();
        }

        private void assignCrewButton_Click(object sender, EventArgs e)
        {
            if (selectFlightComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir uçuş seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (selectCrewComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir mürettebat üyesi seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedFlightLine = flightLines[selectFlightComboBox.SelectedIndex];
            string selectedFlightName = selectedFlightLine.Split(',')[0];

            string selectedCrewLine = crewLines[selectCrewComboBox.SelectedIndex];
            string crewId = selectedCrewLine.Split(',')[0];

            List<string> assignedLines = new List<string>();
            if (File.Exists(assignedCrewsFilePath))
            {
                assignedLines = File.ReadAllLines(assignedCrewsFilePath).ToList();
            }

            int index = assignedLines.FindIndex(line =>
            {
                var parts = line.Split(',');
                return parts.Length > 0 && parts[0] == selectedFlightName;
            });

            if (index >= 0)
            {
                var parts = assignedLines[index].Split(',').ToList();
                if (!parts.Contains(crewId))
                {
                    parts.Add(crewId);
                    assignedLines[index] = string.Join(",", parts);
                }
            }
            else
            {
                string newLine = $"{selectedFlightName},{crewId}";
                assignedLines.Add(newLine);
            }

            File.WriteAllLines(assignedCrewsFilePath, assignedLines);

            MessageBox.Show("Mürettebat başarıyla atandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void editCrewButton_Click(object sender, EventArgs e)
        {
            panelAddCrew.Visible = false;
            panelAssignCrew.Visible = false;
            panelEditCrew.Visible = true;

            if (editCrewComboBox.SelectedIndex >= 0)
            {
                LoadFlightForSelectedCrew();
            }
        }

        private void LoadFlightForSelectedCrew()
        {
            assignedFlightsComboBox.DataSource = null;

            if (!File.Exists(assignedCrewsFilePath))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(editIDTextBox.Text))   
            {
                return;
            }

            string crewId = editIDTextBox.Text.Trim();

            var assignedLines = File.ReadAllLines(assignedCrewsFilePath).ToList();
            List<string> flightForCrew = new List<string>();

            foreach (var line in assignedLines)
            {
                var parts = line.Split(',');
                if (parts.Length < 2)
                    continue;

                string flightName = parts[0];

                if(parts.Skip(1).Contains(crewId))
                {
                    flightForCrew.Add(flightName);
                }
            }

            assignedFlightsComboBox.DataSource = flightForCrew;
        }

        private void editCrewComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = editCrewComboBox.SelectedIndex;
            if (index < 0 || index >= crewLines.Count())
            {
                return;
            }

            string line = crewLines[index];
            var parts = line.Split(',');

            if (parts.Length >= 4)
            {
                editIDTextBox.Text = parts[0];
                editNameTextBox.Text = parts[1];
                editSurnameTextBox.Text = parts[2];
                editRoleTextBox.Text = parts[3];
            }

            LoadFlightForSelectedCrew();
        }

        private void saveCrewButton_Click(object sender, EventArgs e)
        {
            int index = editCrewComboBox.SelectedIndex;
            if (index < 0 || index >= crewLines.Count())
            {
                MessageBox.Show("Geçersiz mürettebat seçimi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (editIDTextBox.Text == "" || editNameTextBox.Text == "" || editSurnameTextBox.Text == "" || editRoleTextBox.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string newId = editIDTextBox.Text.Trim();

            for (int i = 0; i < crewLines.Count; i++)
            {
                if (i == index) continue;
                
                var p = crewLines[i].Split(',');
                if (p.Length > 0 && p[0] == newId)
                {
                    MessageBox.Show("Bu ID zaten mevcut. Lütfen farklı bir ID girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            string updatedLine = $"{editIDTextBox.Text.Trim()},{editNameTextBox.Text.Trim()},{editSurnameTextBox.Text.Trim()},{editRoleTextBox.Text.Trim()}";
            crewLines[index] = updatedLine;
            File.WriteAllLines(crewFilePath, crewLines);

            var crewDisplay = crewLines.Select(line =>
            {
                var parts = line.Split(',');
                return $"{parts[1]} {parts[2]} ({parts[3]}) - ID: {parts[0]}";
            }).ToList();

            selectCrewComboBox.DataSource = new List<string>(crewDisplay);
            editCrewComboBox.DataSource = new List<string>(crewDisplay);

            MessageBox.Show("Mürettebat bilgileri başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void deleteAssignmentButton_Click(object sender, EventArgs e)
        {
            if (assignedFlightsComboBox.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silinecek bir uçuş seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(editIDTextBox.Text))
            {
                MessageBox.Show("Geçersiz mürettebat ID'si.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string crewId = editIDTextBox.Text.Trim();
            string flightToRemove = assignedFlightsComboBox.SelectedItem.ToString();

            if (!File.Exists(assignedCrewsFilePath))
            {
                return;
            }

            var assignedLines = File.ReadAllLines(assignedCrewsFilePath).ToList();
            List<string> newLines = new List<string>();

            foreach (var line in assignedLines)
            {
                var parts = line.Split(',');
                if (parts.Length < 2)
                {
                    continue;
                }
                string flightName = parts[0];
                if (flightName == flightToRemove)
                {
                    var ids = parts.Skip(1).ToList();
                    ids.RemoveAll(id => id == crewId);
                    if (ids.Count > 0)
                    {
                        string newLine = flightName + "," + string.Join(",", ids);
                        newLines.Add(newLine);
                    }
                }
                else
                {
                    newLines.Add(line);
                }
            }

            File.WriteAllLines(assignedCrewsFilePath, newLines);

            LoadFlightForSelectedCrew();

            MessageBox.Show("Atama başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void deleteCrewButton_Click(object sender, EventArgs e)
        {
            if (editCrewComboBox.SelectedIndex < 0 || string.IsNullOrWhiteSpace(editIDTextBox.Text))
            {
                MessageBox.Show("Geçersiz mürettebat seçimi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // bohohohoyt
                return;
            }
            var result = MessageBox.Show("Bu mürettebat üyesini silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            string crewId = editIDTextBox.Text.Trim();

            int index = editCrewComboBox.SelectedIndex;

            if (index >= 0 && index < crewLines.Count)
            {
                crewLines.RemoveAt(index);
                File.WriteAllLines(crewFilePath, crewLines);
            }

            if (File.Exists(assignedCrewsFilePath))
            {
                var assignedLines = File.ReadAllLines(assignedCrewsFilePath).ToList();
                List<string> newAssigned = new List<string>();
                foreach (var line in assignedLines)
                {
                    var parts = line.Split(',');
                    if (parts.Length < 2)
                    {
                        continue;
                    }
                    string flightName = parts[0];
                    var ids = parts.Skip(1).ToList();
                    ids.RemoveAll(id => id == crewId);
                    if (ids.Count > 0)
                    {
                        string newLine = flightName + "," + string.Join(",", ids);
                        newAssigned.Add(newLine);
                    }
                }
                File.WriteAllLines(assignedCrewsFilePath, newAssigned);
            }

            editIDTextBox.Clear();
            editNameTextBox.Clear();
            editSurnameTextBox.Clear();
            editRoleTextBox.Clear();
            assignedFlightsComboBox.DataSource = null;

            assignedFlightsComboBox.DataSource = null;

            ReloadCrewData();

            

            MessageBox.Show("Mürettebat üyesi başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void assignedFlightsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
