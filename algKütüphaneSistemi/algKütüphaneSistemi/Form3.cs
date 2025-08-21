using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace algKütüphaneSistemi
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        class Kullanici
        {
            public string Ad { get; set; }
            public string Kitap { get; set; }
            public bool GecTeslim { get; set; }
        }

        List<Kullanici> kullanicilar = new List<Kullanici>()
        {
        new Kullanici { Ad = "tuğba", Kitap = "suç", GecTeslim = false },
        new Kullanici { Ad = "eda", Kitap = "sefiller", GecTeslim = true },
        new Kullanici { Ad = "eray", Kitap = "baba", GecTeslim = false }
        };

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Lütfen kullanıcı adı giriniz.");
                return;
            }
            var kullanici = kullanicilar.FirstOrDefault(k => k.Ad.ToLower() == input);
            if (kullanici != null)
            {
                label3.Text = "Kitap: " + kullanici.Kitap;
                label4.Text = kullanici.GecTeslim ? "GEÇ GETİRDİ" : "ZAMANINDA GETİRDİ";
                label5.ForeColor = kullanici.GecTeslim ? Color.Red : Color.Green;
            }
            else
            {
                label3.Text = "Kullanıcı bulunamadı.";
                label4.Text = "";
            }
        }
    }
}
