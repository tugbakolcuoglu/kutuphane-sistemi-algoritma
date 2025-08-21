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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public class Kitap
        {
            public string Baslik { get; set; }
            public string Yazar { get; set; }
            public int Yil { get; set; }
            public int Sayfa { get; set; }
            public string Tur { get; set; }
            public int Stok { get; set; }
        }

        public class Uye
        {
            public string AdSoyad { get; set; }
            public string Numara { get; set; }
            public string Eposta { get; set; }
        }
        public class Odunc
        {
            public Kitap Kitap { get; set; }
            public Uye Uye { get; set; }
            public DateTime OduncTarihi { get; set; }
            public DateTime IadeTarihi { get; set; }
            public bool IadeEdildi { get; set; }
        }

        List<Kitap> kitaplar = new List<Kitap>();
        List<Uye> uyeler = new List<Uye>();
        List<Odunc> oduncler = new List<Odunc>();

        private void button1_Click(object sender, EventArgs e)
        {
            Kitap yeniKitap = new Kitap()
            {
                Baslik = textBox1.Text,
                Yazar = textBox2.Text,
                Yil = Convert.ToInt32(textBox3.Text),
                Sayfa = Convert.ToInt32(textBox4.Text),
                Tur = comboBox1.SelectedItem.ToString(),
                Stok = Convert.ToInt32(textBox5.Text)
            };

            kitaplar.Add(yeniKitap);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = kitaplar;
            comboBox2.DataSource = null;
            comboBox2.DataSource = kitaplar.Select(k => k.Baslik).ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Uye yeniUye = new Uye()
            {
                AdSoyad = textBox6.Text,
                Numara = textBox7.Text,
                Eposta = textBox8.Text
            };

            uyeler.Add(yeniUye);
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = uyeler;
            comboBox3.DataSource = null;
            comboBox3.DataSource = uyeler.Select(u => u.AdSoyad).ToList();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var kitap = kitaplar.FirstOrDefault(k => k.Baslik == comboBox2.SelectedItem.ToString());
            comboBox3.DataSource = null;
            comboBox3.DataSource = uyeler.Select(u => u.AdSoyad).ToList();
            var uye = uyeler.FirstOrDefault(u => u.AdSoyad == comboBox3.SelectedItem.ToString());

            if (kitap != null && kitap.Stok > 0)
            {
                Odunc odunc = new Odunc()
                {
                    Kitap = kitap,
                    Uye = uye,
                    OduncTarihi = dateTimePicker1.Value,
                    IadeTarihi = dateTimePicker2.Value,
                    IadeEdildi = false
                };
                oduncler.Add(odunc);
                kitap.Stok--;
                dataGridView3.DataSource = null;
                dataGridView3.DataSource = oduncler;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string kitapAdi = dataGridView1.CurrentRow.Cells["KitapAdi"].Value.ToString();
                var odunc = oduncler.FirstOrDefault(o => o.Kitap.Baslik == kitapAdi && !o.IadeEdildi);
                if (odunc != null)
                {
                    odunc.IadeEdildi = true;
                    odunc.Kitap.Stok++;
                    dataGridView3.DataSource = null;
                    dataGridView3.DataSource = oduncler;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var geciken = oduncler.Where(o => o.IadeTarihi < DateTime.Now && !o.IadeEdildi).ToList();
            dataGridView3.DataSource = null;
            dataGridView3.DataSource = geciken;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }
    }
}
