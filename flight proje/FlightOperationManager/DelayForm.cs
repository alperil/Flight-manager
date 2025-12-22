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
    public partial class DelayForm : Form
    {
        List<Flight> tumUcuslar = new List<Flight>();

        List<string> hamSatirlar = new List<string>();

        string dataKlasoru;
        string dosyaYolu;

        public DelayForm()
        {
            InitializeComponent();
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
            tumUcuslar.Clear();
            hamSatirlar.Clear();
            cmbUcusSecimi.Items.Clear();

            foreach (string satir in satirlar)
            {
                string[] parcalar = satir.Split(',');

                hamSatirlar.Add(satir);

                Flight ucus = new Flight();

                ucus.FlightNumber = parcalar[0];
                ucus.Destination = parcalar[2];
                ucus.Status = parcalar[6];
                ucus.GateNumber = parcalar[7];
                ucus.DelayReason = parcalar[8];
                // tk2002,ankara,ist,24-12-2025,10000,Yolcu,Gecikmeli,-,Teknik Arıza,2
                tumUcuslar.Add(ucus);
                cmbUcusSecimi.Items.Add(ucus.FlightNumber + " - " + ucus.Destination);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbUcusSecimi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen listeden bir uçuş seçiniz.");
                return;
            }
            if (cmbGecikmeSebebi.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir gecikme sebebi seçiniz.");
                return;
            }

            int index = cmbUcusSecimi.SelectedIndex;
            Flight secilen = tumUcuslar[index];

            // Verileri Güncelle
            secilen.Status = "Gecikmeli";
            secilen.DelayReason = cmbGecikmeSebebi.SelectedItem.ToString();
            secilen.DelayDuration = (int)nudGecikmeSure.Value;

            // Eski ham satırı alıyoruz
            string eskiSatir = hamSatirlar[index];
            string[] eskiParcalar = eskiSatir.Split(',');

            // [0]No, [1]Nereden, [2]Nereye, [3]Tarih, [4]Tip
            string temelKisim = $"{eskiParcalar[0]},{eskiParcalar[1]},{eskiParcalar[2]},{eskiParcalar[3]},{eskiParcalar[4]},{eskiParcalar[5]}";
            MessageBox.Show(temelKisim);
            return;
/*
            // [5]Status, [6]Gate, [7]Reason, [8]Duration
            //string yeniSatir = $"{temelKisim},{secilen.Status},{secilen.GateNumber},{secilen.DelayReason},{secilen.DelayDuration}";
            string yeniSatir = $"{eskiParcalar[0]},{eskiParcalar[1]},{eskiParcalar[2]},{eskiParcalar[3]},{eskiParcalar[4]},{eskiParcalar[5]},{secilen.Status},{secilen.GateNumber},{secilen.DelayReason},{secilen.DelayDuration}";
            // Ham listeyi güncelle
            hamSatirlar[index] = yeniSatir;

            // Dosyaya yaz  
            StreamWriter yenidosya = new StreamWriter(dosyaYolu, false);
            foreach (string satir in hamSatirlar)
            {
                yenidosya.WriteLine(satir);
            }
            yenidosya.Close();
            MessageBox.Show("Gecikme kaydedildi!");
           */ 
        }

        private void cmbUcusSecimi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}