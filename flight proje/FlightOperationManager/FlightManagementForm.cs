using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace FlightOperationManager
{

    struct ucusbilgi
    {
        public string ucusadi;
        public string nereden;
        public string nereye;
        public DateTime tarih;
        public string tip;
        public int mesafeKm;
    }

    public partial class FlightManagementForm : Form
    {
        List<ucusbilgi> ucuslist = new List<ucusbilgi>();
        List<ucusbilgi> editucus = new List<ucusbilgi>();
        ucusbilgi ucus = new ucusbilgi();
        string klasor = "Data";
        string flight = "Ucusdata.txt";

        public FlightManagementForm()
        {
            InitializeComponent();
        }



        private void ucusekle_Click(object sender, EventArgs e)
        {
            ucuseklepanel.Visible = !ucuseklepanel.Visible;
            if (ucuseditpanel.Visible) ucuseditpanel.Visible = false;
            if (ucuseklepanel.Visible) txtDistanceAdd.Visible = true;
            if (ucuseklepanel.Visible) labelDistanceAdd.Visible = true;
            if (!ucuseklepanel.Visible) txtDistanceAdd.Visible = false;
            if (!ucuseklepanel.Visible) labelDistanceAdd.Visible = false;
        }

        private void ucuseklekaydet_Click(object sender, EventArgs e)
        {
            
            if (ucusad.Text == "" || ucusnereden.Text == "" || ucusnereye.Text == "" || ucustip.SelectedItem == null || txtDistanceAdd.Text == "")
            {
                MessageBox.Show("Lütfen tüm boşlukları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtDistanceAdd.Text, out int girilenMesafe) || girilenMesafe <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir mesafe değeri girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ucustarih.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("Lütfen geçerli bir tarih girin eski bir tarih girilemez.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (girilenMesafe > 1000)
            {
                DialogResult riskOnayi = MessageBox.Show(
                    $"Dikkat: Uçuş mesafesi {girilenMesafe} KM (1000 KM ve üstü). Uçuş yüksek riskli olarak kaydedilecektir. Devam etmek ister misin?",
                    "Yüksek risk",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (riskOnayi == DialogResult.No)
                {
                    return;
                }
            }


            if (!Directory.Exists(klasor)) Directory.CreateDirectory(klasor);
            string datadosya = Path.Combine(klasor, flight);


            UcuslariYukle();
            if (ucuslist.Any(i => i.ucusadi.Equals(ucusad.Text, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Böyle bir uçuş zaten mevcut, lütfen başka bir uçuş ismi ekleyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (StreamWriter sw = new StreamWriter(datadosya, true))
                {
                    string tarihStr = ucustarih.Value.ToString("dd-MM-yyyy");
                    string satir = $"{ucusad.Text},{ucusnereden.Text},{ucusnereye.Text},{tarihStr},{ucustip.SelectedItem},{girilenMesafe},Zamanında,-,-,0";
                    sw.WriteLine(satir);
                }

                MessageBox.Show("Uçuş başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ucusekleiptal_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ucusekleiptal_Click(object sender, EventArgs e)
        {
            ucuseklepanel.Visible = false;
            ucusad.Text = "";
            ucusnereden.Text = "";
            ucusnereye.Text = "";
            ucustip.SelectedItem = null;
            ucustarih.Value = DateTime.Now;
            txtDistanceAdd.Text = "";
            txtDistanceAdd.Visible = false;
            labelDistanceAdd.Visible = false;
        }


        private void ucusedit_Click(object sender, EventArgs e)
        {
            ucuseditpanel.Visible = !ucuseditpanel.Visible;
            if (ucuseklepanel.Visible) ucuseklepanel.Visible = false;
            if (ucuseditpanel.Visible) txtDistanceAdd.Visible = true;
            if (ucuseditpanel.Visible) labelDistanceAdd.Visible = true;
            if (!ucuseditpanel.Visible) txtDistanceAdd.Visible = false;
            if (!ucuseditpanel.Visible) labelDistanceAdd.Visible = false;

            UcuslariYukle();
        }

        private void ucuslar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ucuslar.SelectedItem == null) return;

            var secilenUcusAdi = ucuslar.SelectedItem.ToString();
            var secilen = ucuslist.FirstOrDefault(u => u.ucusadi.Equals(secilenUcusAdi, StringComparison.OrdinalIgnoreCase));

            if (secilen.ucusadi != null)
            {
                string datadosya = Path.Combine(klasor, flight);
                string[] satirlar = File.ReadAllLines(datadosya);
                ucuslist.Clear();
                foreach (string satir in satirlar)
                {
                    string[] parca = satir.Split(',');
                    if (parca.Length >= 4)
                    {
                        ucusbilgi ucuslar = new ucusbilgi();
                        ucuslar.ucusadi = parca[0];
                        ucuslar.nereden = parca[1];
                        ucuslar.nereye = parca[2];
                        ucuslar.tarih = DateTime.Parse(parca[3]);
                        ucuslar.tip = parca[4];
                        ucuslar.mesafeKm = int.Parse(parca[5]);

                        ucuslist.Add(ucuslar);
                    }
                }
                foreach (ucusbilgi i in ucuslist)
                {

                    if (i.ucusadi == ucuslar.SelectedItem.ToString())
                    {
                        ucusadiedit.Text = i.ucusadi;
                        ucuseditnereden.Text = i.nereden;
                        ucuseditnereye.Text = i.nereye;
                        ucusedittarih.Value = i.tarih;
                        ucusedittip.SelectedItem = i.tip;
                        txtDistanceAdd.Text = i.mesafeKm.ToString();

                    }
                }


            }
        }


        private void ucuseditkaydet_Click(object sender, EventArgs e)
        {
            if (ucuslar.SelectedItem == null || ucusadiedit.Text == "" || ucuseditnereden.Text == "" || ucuseditnereye.Text == "" || ucusedittip.SelectedItem == null || txtDistanceAdd.Text == null)
            {
                MessageBox.Show("Lütfen tüm boşlukları doldurun", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (ucusedittarih.Value < DateTime.Now)
            {
                MessageBox.Show("Uçuş eski bir tarih olamaz, geçerli tarih girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtDistanceAdd.Text, out int girilenMesafe) || girilenMesafe <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir mesafe değeri girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            editucus.Clear();
            string datadosya = Path.Combine(klasor, flight);
            string[] satirlar = File.ReadAllLines(datadosya);
            ucuslist.Clear();
            foreach (string satir in satirlar)
            {
                string[] parca = satir.Split(',');
                if (parca.Length >= 4)
                {
                    ucusbilgi ucuslar = new ucusbilgi();
                    ucuslar.ucusadi = parca[0];
                    ucuslar.nereden = parca[1];
                    ucuslar.nereye = parca[2];
                    ucuslar.tarih = DateTime.Parse(parca[3]);
                    ucuslar.tip = parca[4];
                    ucuslar.mesafeKm = int.Parse(parca[5]);

                    ucuslist.Add(ucuslar);
                }
            }
            foreach (ucusbilgi i in ucuslist)
            {
                if (ucuslar.SelectedItem.ToString() != i.ucusadi)
                {
                    editucus.Add(i);
                }
            }
            ucus.ucusadi = ucusadiedit.Text;
            ucus.nereye = ucuseditnereye.Text;
            ucus.nereden = ucuseditnereden.Text;
            ucus.tarih = ucusedittarih.Value;
            ucus.tip = ucusedittip.SelectedItem.ToString();
            ucus.mesafeKm = int.Parse(txtDistanceAdd.Text);
            editucus.Add(ucus);
            StreamWriter yenidosya = new StreamWriter(datadosya, false);
            foreach (ucusbilgi i in editucus)
            {
                yenidosya.WriteLine(i.ucusadi + "," + i.nereden + "," + i.nereye + "," + i.tarih.ToString("dd-MM-yyyy") + "," + i.tip + "," + i.mesafeKm + ",Zamanında,-,-,0");
            }
            yenidosya.Close();
            MessageBox.Show("Uçuş başarıyla düzenlendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //dipnot: yoruldum
            ucusedit_Click(sender, e);
        }

        private void ucussil_Click(object sender, EventArgs e)
        {
            if (ucuslar.SelectedItem == null || ucusadiedit.Text == "" || ucuseditnereden.Text == "" || ucuseditnereye.Text == "" || ucusedittip.SelectedItem == null || txtDistanceAdd.Text == null)
            {
                MessageBox.Show("Lütfen tüm boşlukları doldurun", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (ucusedittarih.Value < DateTime.Now)
            {
                MessageBox.Show("Lütfen geçerli bir tarih girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtDistanceAdd.Text, out int girilenMesafe) || girilenMesafe <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir mesafe değeri girin", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            editucus.Clear();
            string datadosya = Path.Combine(klasor, flight);
            string[] satirlar = File.ReadAllLines(datadosya);
            ucuslist.Clear();
            foreach (string satir in satirlar)
            {
                string[] parca = satir.Split(',');
                if (parca.Length >= 4)
                {
                    ucusbilgi ucuslar = new ucusbilgi();
                    ucuslar.ucusadi = parca[0];
                    ucuslar.nereden = parca[1];
                    ucuslar.nereye = parca[2];
                    ucuslar.tarih = DateTime.Parse(parca[3]);
                    ucuslar.tip = parca[4];
                    ucuslar.mesafeKm = int.Parse(parca[5]);

                    ucuslist.Add(ucuslar);
                }
            }
            foreach (ucusbilgi i in ucuslist)
            {
                if (ucuslar.SelectedItem.ToString() != i.ucusadi)
                {
                    editucus.Add(i);
                }
            }
            StreamWriter yenidosya = new StreamWriter(datadosya, false);
            foreach (ucusbilgi i in editucus)
            {
                yenidosya.WriteLine(i.ucusadi + "," + i.nereden + "," + i.nereye + "," + i.tarih.ToString("dd-MM-yyyy") + "," + i.tip + "," + i.mesafeKm + ",Zamanında,-,-,0");
            }
            yenidosya.Close();
            MessageBox.Show("Uçuş başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ucusedit_Click(sender, e);
        }

        private void ucuseditiptal_Click(object sender, EventArgs e)
        {
            ucuseditpanel.Visible = false;
            labelDistanceAdd.Visible = false;
            txtDistanceAdd.Visible = false;
        }


        private void UcuslariYukle()
        {
            string datadosya = Path.Combine(klasor, flight);
            ucuslist.Clear();
            ucuslar.Items.Clear();

            if (!File.Exists(datadosya)) return;

            try
            {
                string[] satirlar = File.ReadAllLines(datadosya);

                foreach (string satir in satirlar)
                {
                    string[] parca = satir.Split(',');

                    if (parca.Length >= 6)
                    {
                        ucusbilgi u = new ucusbilgi();


                        if (DateTime.TryParse(parca[3], out u.tarih) && int.TryParse(parca[5], out u.mesafeKm))
                        {
                            u.ucusadi = parca[0];
                            u.nereden = parca[1];
                            u.nereye = parca[2];
                            u.tip = parca[4];

                            ucuslist.Add(u);

                            ucuslar.Items.Add(u.ucusadi);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading flight data.: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void label1_Click(object sender, EventArgs e) { }
        private void ucusad_TextChanged(object sender, EventArgs e) { }
        private void ucusnereden_TextChanged(object sender, EventArgs e) { }
        private void ucusnereye_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void ucustarih_ValueChanged(object sender, EventArgs e) { }
        private void ucustip_SelectedIndexChanged(object sender, EventArgs e) { }
        private void ucuseklepanel_Paint(object sender, PaintEventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void ucuseditpanel_Paint(object sender, PaintEventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void ucusadiedit_TextChanged(object sender, EventArgs e) { }
        private void ucuseditnereden_TextChanged(object sender, EventArgs e) { }
        private void ucuseditnereye_TextChanged(object sender, EventArgs e) { }
        private void ucusedittip_SelectedIndexChanged(object sender, EventArgs e) { }
        private void ucusedittarih_ValueChanged(object sender, EventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}