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
    }
   
    public partial class FlightManagementForm : Form    
    {
        List<ucusbilgi> ucuslist = new List<ucusbilgi>();
        List<ucusbilgi> editucus = new List<ucusbilgi>();
        string klasor = "Data";
        string flight = "Ucusdata.txt";
        ucusbilgi ucus = new ucusbilgi();
        public FlightManagementForm()
        {
            InitializeComponent();
        }

        private void ucusekle_Click(object sender, EventArgs e)
        {
          if(ucuseklepanel.Visible == false) { 
                ucuseklepanel.Visible = true;
            }else
            {
                ucuseklepanel.Visible = false;
            }
          if(ucuseditpanel.Visible == true)
            {
                ucuseditpanel.Visible = false;
            }
        }

        private void ucusedit_Click(object sender, EventArgs e)
        {
            string datadosya = Path.Combine(klasor, flight);
            if (!File.Exists(datadosya))
            {
                MessageBox.Show("Hiç uçuş eklenmemiş görünüyor. Lütfen önce uçuş ekleyin", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (ucuseditpanel.Visible == false)
            {
                ucuseditpanel.Visible = true;
            }
            else
            {
                ucuseditpanel.Visible = false;
            }
            if (ucuseklepanel.Visible == true)
            {
                ucuseklepanel.Visible = false;
            }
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

                    ucuslist.Add(ucuslar);
                }
            }
            if (ucuslist.Count == 0)
            {
                MessageBox.Show("Hiç uçuş eklenmemiş görünüyor. Lütfen önce uçuş ekleyin", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ucuseditpanel.Visible = false;
                return;
            }
            ucuslar.Items.Clear();
            foreach (ucusbilgi i in ucuslist)
            {
                ucuslar.Items.Add(i.ucusadi);
            }
            ucuseditnereden.Text = "";
            ucuseditnereye.Text = "";
            ucusadiedit.Text = "";
            ucusedittip.SelectedItem = null;
            ucusedittarih.Value = DateTime.Now;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ucusad_TextChanged(object sender, EventArgs e)
        {

        }

        private void ucusnereden_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void ucustip_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ucuseklepanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ucuseklekaydet_Click(object sender, EventArgs e)
        {
            if (ucusad.Text == "" || ucusnereden.Text == "" || ucusnereye.Text == "" || ucustip.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(ucustarih.Value < DateTime.Now)
            {
                MessageBox.Show("Lütfen geçerli bir tarih girin eski bir tarih girilemez.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }
            if (!File.Exists(Path.Combine(klasor, flight)))
            {
                File.Create(Path.Combine(klasor, flight)).Close();
            }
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

                    ucuslist.Add(ucuslar);
                }
            }
            foreach(ucusbilgi i in ucuslist)
            {
                if (i.ucusadi == ucusad.Text){ 
                    MessageBox.Show("Bu uçuş adı zaten mevcut, lütfen farklı bir uçuş adı girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            ucus.ucusadi = ucusad.Text;
            ucus.nereden = ucusnereden.Text;
            ucus.nereye = ucusnereye.Text;
            ucus.tarih = ucustarih.Value;
            ucus.tip = ucustip.SelectedItem.ToString();
           
            

            StreamWriter dosya = new StreamWriter(Path.Combine(klasor, flight), true);
            dosya.WriteLine(ucus.ucusadi + "," + ucus.nereden + "," + ucus.nereye + "," + ucus.tarih.ToString("dd-MM-yyyy") + "," + ucus.tip + ",Zamanında,-,-,0");
            dosya.Close();
            MessageBox.Show("Uçuş başarıyla eklendi!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
  
        }

        private void ucusnereye_TextChanged(object sender, EventArgs e)
        {

        }

        private void ucustarih_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ucusekleiptal_Click(object sender, EventArgs e)
        {
            ucuseklepanel.Visible = false;
            ucusad.Text = "";
            ucusnereden.Text = "";
            ucusnereye.Text = "";
            ucustip.SelectedItem = null;
            ucustarih.Value = DateTime.Now;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void ucuslar_SelectedIndexChanged(object sender, EventArgs e)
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

                    ucuslist.Add(ucuslar);
                }
            }
            foreach(ucusbilgi i in ucuslist)
            {

                if (i.ucusadi == ucuslar.SelectedItem.ToString())
                {
                    ucusadiedit.Text = i.ucusadi;
                    ucuseditnereden.Text = i.nereden;
                    ucuseditnereye.Text = i.nereye;
                    ucusedittarih.Value = i.tarih;
                    ucusedittip.SelectedItem = i.tip;

                }
            }

        }

        private void ucuseditpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void ucusadiedit_TextChanged(object sender, EventArgs e)
        {

        }

        private void ucuseditnereye_TextChanged(object sender, EventArgs e)
        {

        }

        private void ucuseditnereden_TextChanged(object sender, EventArgs e)
        {

        }

        private void ucusedittip_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ucusedittarih_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ucuseditkaydet_Click(object sender, EventArgs e)
        {
            if (ucuslar.SelectedItem == null || ucusadiedit.Text == "" || ucuseditnereden.Text == "" || ucuseditnereye.Text == "" || ucusedittip.SelectedItem == null)
            {
                MessageBox.Show("Lütfen boş alan bırakmayınız", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(ucusedittarih.Value < DateTime.Now)
            {
                MessageBox.Show("Lütfen geçerli bir tarih girin eski bir tarih girilemez.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                    ucuslist.Add(ucuslar);
                }
            }
            foreach(ucusbilgi i in ucuslist)
            {
                if(ucuslar.SelectedItem.ToString() != i.ucusadi)
                {
                    editucus.Add(i);
                }
            }
            ucus.ucusadi = ucusadiedit.Text;
            ucus.nereye = ucuseditnereye.Text;
            ucus.nereden = ucuseditnereden.Text;
            ucus.tarih = ucusedittarih.Value;
            ucus.tip = ucusedittip.SelectedItem.ToString();
            editucus.Add(ucus);
            StreamWriter yenidosya = new StreamWriter(datadosya, false);
            foreach(ucusbilgi i in editucus)
            {
                yenidosya.WriteLine(i.ucusadi + "," + i.nereden + "," + i.nereye + "," + i.tarih.ToString("dd-MM-yyyy") + "," + i.tip + ",Zamanında,-,-,0");
            }
            yenidosya.Close();
            MessageBox.Show("Uçuş başarıyla düzenlendi.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //dipnot: yoruldum
            ucusedit_Click(sender, e);
        }

        private void ucussil_Click(object sender, EventArgs e)
        {
            if(ucuslar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir uçuş seçiniz", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                yenidosya.WriteLine(i.ucusadi + "," + i.nereden + "," + i.nereye + "," + i.tarih.ToString("dd-MM-yyyy") + "," + i.tip + ",Zamanında,-,-,0");
            }
            yenidosya.Close();
            MessageBox.Show("Uçuş başarıyla silindi.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ucusedit_Click(sender, e);

        }

        private void ucuseditiptal_Click(object sender, EventArgs e)
        {
            ucusedit_Click(sender, e);
        }
    }
}
