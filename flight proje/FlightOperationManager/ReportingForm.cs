using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace FlightOperationManager
{
    // Uçuş Bilgisi Yapısı (FlightManagementForm ile uyumlu olmalı)
    public struct RaporUcusBilgisi
    {
        public string ucusadi;
        public int mesafeKm; // Risk ve Yakıt Hesaplama için kritik
    }

    public partial class ReportingForm : Form
    {
        private List<RaporUcusBilgisi> tumUcuslar = new List<RaporUcusBilgisi>();
        private string klasor = "Data";
        private string flightDosya = "Ucusdata.txt";
        
        // Yakıt hesaplaması için basit bir katsayı (örnek: 1 KM başına 150 birim yakıt)
        private const int YAKIT_KAT_SAYISI = 150; 
        
        public ReportingForm()
        {
            InitializeComponent();
            InitializeDataGridView();
            UcusVerileriniYukle();
        }

        // DataGridView'in sütunlarını tanımlama (Designer'da yoksa zorunlu)
        private void InitializeDataGridView()
        {
            // DataGridView'i (varsayılan adı dataGridView1) temizle
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.AutoGenerateColumns = false;

            // Sütunları tanımla
            dataGridView1.Columns.Add("UcusAdi", "Uçuş Adı");
            dataGridView1.Columns.Add("Mesafe", "Mesafe (KM)");
            dataGridView1.Columns.Add("EkSutun", "Ek Bilgi"); // Dinamik olarak değişir
            
            // Genişlik ayarları (isteğe bağlı)
            dataGridView1.Columns["UcusAdi"].Width = 120;
            dataGridView1.Columns["Mesafe"].Width = 100;
            dataGridView1.Columns["EkSutun"].Width = 150;
        }

        // Veri dosyasından sadece gereken uçuş adı ve mesafe bilgisini yükler
        private void UcusVerileriniYukle()
        {
            tumUcuslar.Clear();
            string datadosya = Path.Combine(klasor, flightDosya);

            if (!File.Exists(datadosya)) return;

            try
            {
                string[] satirlar = File.ReadAllLines(datadosya);
                
                foreach (string satir in satirlar)
                {
                    string[] parca = satir.Split(',');
                    // Format: Ad, Nereden, Nereye, Tarih, Tip, Mesafe, ... (Mesafe 5. indiste)
                    if (parca.Length >= 6) 
                    {
                        if (int.TryParse(parca[5], out int mesafe))
                        {
                            tumUcuslar.Add(new RaporUcusBilgisi
                            {
                                ucusadi = parca[0],
                                mesafeKm = mesafe
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                 MessageBox.Show($"Uçuş verileri yüklenirken hata oluştu: {ex.Message}", "Veri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Yakıt Hesaplama Raporu butonu (YaktHesaplamaRaporu_Click)
        private void YaktHesaplamaRaporu_Click(object sender, EventArgs e)
        {
            UcusVerileriniYukle();
            dataGridView1.Rows.Clear();
            
            if (tumUcuslar.Count == 0)
            {
                MessageBox.Show("Raporlanacak uçuş verisi bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // DataGridView başlığını Yakıt'a ayarla
            dataGridView1.Columns["EkSutun"].HeaderText = "Gerekli Yakıt (Birim)";
            
            foreach (var ucus in tumUcuslar)
            {
                // Basit Yakıt Formülü: Mesafe * Katsayı
                int gerekliYakıt = ucus.mesafeKm * YAKIT_KAT_SAYISI; 
                
                // DataGridView'e satır ekle
                dataGridView1.Rows.Add(
                    ucus.ucusadi, 
                    ucus.mesafeKm, 
                    gerekliYakıt.ToString("N0") // Binlik ayraç ekleyerek görselleştir
                );
            }
            // Başlıklar güncellenirken AutoSizeColumnsMode'u geçici olarak kapatmak daha iyi performans verebilir.
            dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        // Riskli Uçuşlar Raporu butonu (RiskliUcuslarRaporu_Click)
        private void RiskliUcuslarRaporu_Click(object sender, EventArgs e)
        {
            UcusVerileriniYukle();
            dataGridView1.Rows.Clear();
            
            if (tumUcuslar.Count == 0)
            {
                MessageBox.Show("Raporlanacak uçuş verisi bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            // DataGridView başlığını Risk Durumu'na ayarla
            dataGridView1.Columns["EkSutun"].HeaderText = "Risk Durumu";

            // 1000 KM üzeri uçuşları filtrele
            var riskliUcuslar = tumUcuslar.Where(u => u.mesafeKm > 1000).ToList();
            
            if (riskliUcuslar.Count == 0)
            {
                MessageBox.Show("1000 KM üzeri riskli uçuş bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var ucus in riskliUcuslar)
            {
                // DataGridView'e satır ekle
                int rowIndex = dataGridView1.Rows.Add(
                    ucus.ucusadi, 
                    ucus.mesafeKm, 
                    "YÜKSEK RİSK"
                );
                
                // Riskli satırı kırmızı yap (Görselleştirme)
                dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
            }
            
            dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        // Designer Metotları
        private void ReportingForm_Load(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}