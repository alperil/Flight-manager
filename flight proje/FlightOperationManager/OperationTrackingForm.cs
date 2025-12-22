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


namespace FlightOperationManager
{

    public partial class OperationTrackingForm : Form
    {
        // Ana listemiz
        List<Flight> ucusListesi = new List<Flight>();
        string dataKlasoru;
        string dosyaYolu;

        public OperationTrackingForm()
        {
            InitializeComponent();
            dataKlasoru = Path.Combine(System.Windows.Forms.Application.StartupPath, "Data");
            dosyaYolu = Path.Combine(dataKlasoru, "Ucusdata.txt");
        }

        // FORM AÇILINCA
        private void OperationTrackingForm_Load(object sender, EventArgs e)
        {

            // Program açılınca verileri oku
            ListeyiYenile();
        }

        public void ListeyiYenile()
        {
            dgvUcuslar.AutoGenerateColumns = false;
            ucusListesi.Clear();

            if (File.Exists(dosyaYolu))
            {
                string[] satirlar = File.ReadAllLines(dosyaYolu);

                foreach (string satir in satirlar)
                {
                    if (string.IsNullOrWhiteSpace(satir)) continue;

                    string[] parcalar = satir.Split(',');

                    // FlightManagementForm en az 5 veri kaydediyor. 
                    if (parcalar.Length < 5) continue;

                    Flight ucus = new Flight();

                    ucus.FlightNumber = parcalar[0];
                    ucus.Destination = parcalar[2];

                    // 6. Sıra: Durum (Varsa al, yoksa 'Zamanında' de)
                    ucus.Status = parcalar.Length > 6 ? parcalar[6] : "Zamanında";

                    // 7. Sıra: Kapı (Varsa al, yoksa '-' koy)
                    ucus.GateNumber = parcalar.Length > 7 ? parcalar[7] : "-";

                    // 8. Sıra: Gecikme Sebebi
                    ucus.DelayReason = parcalar.Length > 8 ? parcalar[8] : "-";

                    // 9. Sıra: Gecikme Süresi
                    if (parcalar.Length > 8)
                    {
                        int sure;
                        int.TryParse(parcalar[9], out sure);
                        ucus.DelayDuration = sure;
                    }
                    else
                    {
                        ucus.DelayDuration = 0;
                    }

                    ucusListesi.Add(ucus);
                }
            }

            dgvUcuslar.DataSource = null;
            dgvUcuslar.DataSource = ucusListesi;
            dgvUcuslar.Refresh();

            // ---------------------------------------------------------
            // 2. RENKLENDİRME İŞLEMİ
            // ---------------------------------------------------------
            foreach (DataGridViewRow row in dgvUcuslar.Rows)
            {
                Flight siradakiUcus = (Flight)row.DataBoundItem;

                if (siradakiUcus != null)
                {
                    // Durum "Gecikmeli" ise KIRMIZI
                    if (siradakiUcus.Status == "Gecikmeli")
                    {
                        row.DefaultCellStyle.BackColor = Color.Salmon;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                    // Durum "Kapıda" VEYA "Zamanında" ise YEŞİL
                    else if (siradakiUcus.Status == "Kapıda" || siradakiUcus.Status == "Zamanında")
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }



        // GECİKME EKLEME BUTONU
        private void btnGecikmeAc_Click(object sender, EventArgs e)
        {
            // 1. Gecikme Formunu Aç
            DelayForm form = new DelayForm();
            form.ShowDialog(); // Kod burada bekler, form kapanınca devam eder

            ListeyiYenile();

            MessageBox.Show("Tablo güncellendi.");
        }
        // Kapı Atama Butonu
        private void btnKapiAtama_Click(object sender, EventArgs e)
        {
            // 1. Kapı Atama Formunu Aç
            GateAssignmentForm form = new GateAssignmentForm();
            form.ShowDialog(); // Form kapanana kadar bekle

            // 2. Form kapandı, dosya değişti.
            ListeyiYenile();
        }

        private void dgvUcuslar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}