using FlightOperationManager.Models;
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
    public partial class GateAssignmentForm : Form
    {
        List<Flight> tumUcuslar = new List<Flight>();

        List<string> hamSatirlar = new List<string>();

        string dataKlasoru;
        string dosyaYolu;

        public GateAssignmentForm()
        {
            InitializeComponent();

            // Dosya PATH
            dataKlasoru = Path.Combine(System.Windows.Forms.Application.StartupPath, "Data");
            dosyaYolu = Path.Combine(dataKlasoru, "Ucusdata.txt");

            VerileriYukle();
        }

        private void VerileriYukle()
        {
            if (!File.Exists(dosyaYolu))
            {
                File.Create(dosyaYolu).Close();
                return;
            }

            string[] satirlar = File.ReadAllLines(dosyaYolu);

            // Listeleri temizle
            tumUcuslar.Clear();
            hamSatirlar.Clear();
            cmbUcusSecimi.Items.Clear();

            foreach (string satir in satirlar)
            {
                if (string.IsNullOrWhiteSpace(satir)) continue;
                string[] parcalar = satir.Split(',');

                // 5 Veriden az veri varsa hata vardır koşul satırımız
                if (parcalar.Length < 5) continue;

                // Ham satırı hafızaya al
                hamSatirlar.Add(satir);

                Flight ucus = new Flight();
                ucus.FlightNumber = parcalar[0];
                ucus.Destination = parcalar[2];

                // Listeye ekle
                tumUcuslar.Add(ucus);

                // Kutuyu doldur
                cmbUcusSecimi.Items.Add(ucus.FlightNumber + " - " + ucus.Destination);
            }
        }

        private void btnKapiAta_Click(object sender, EventArgs e)
        {
            // 1. Kontroller
            if (cmbUcusSecimi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir uçuş seçiniz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtKapiNo.Text))
            {
                MessageBox.Show("Lütfen bir kapı numarası giriniz.");
                return;
            }

            // 2. Seçilen satırı bul
            int index = cmbUcusSecimi.SelectedIndex;

            string eskiSatir = hamSatirlar[index];
            string[] eskiParcalar = eskiSatir.Split(',');


            // [0]No, [1]Nereden, [2]Nereye, [3]Tarih, [4]Tip
            string temelKisim = $"{eskiParcalar[0]},{eskiParcalar[1]},{eskiParcalar[2]},{eskiParcalar[3]},{eskiParcalar[4]},{eskiParcalar[5]}";

            // [5] Durum: Varsa koru, yoksa "Zamanında"
            string durum = eskiParcalar.Length > 5 ? eskiParcalar[6] : "Zamanında";
            if (durum == "Zamanında") durum = "Kapıda";

            // [6] KAPI: Yeni girilen kapı numarasını al
            string yeniKapi = txtKapiNo.Text.Trim();

            // [7] Gecikme Sebebi
            string sebep = eskiParcalar.Length > 7 ? eskiParcalar[8] : "-";

            // [8] Gecikme Süresi: Varsa koru, yoksa 0
            string sure = eskiParcalar.Length > 8 ? eskiParcalar[8] : "0";



            string yeniSatir = $"{temelKisim},{durum},{yeniKapi},{sebep},{sure}";

            // 4. Listeyi ve Dosyayı Güncelle
            hamSatirlar[index] = yeniSatir;
            File.WriteAllLines(dosyaYolu, hamSatirlar);

            MessageBox.Show($"Kapı ataması yapıldı!\n{eskiParcalar[0]} -> Kapı {yeniKapi}");
            this.Close();
        }

        private void cmbUcusSecimi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtKapiNo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}