using FireSharp; // Firebase kütüphanesi
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TedarikOtomasyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Oluşturduğumuz ortak sınıfı kullanarak bağlantıyı kuruyoruz
                FirebaseBaglanti.client = new FirebaseClient(FirebaseBaglanti.config);

                if (FirebaseBaglanti.client == null)
                {
                    MessageBox.Show("Bağlantı başarısız! İnternetini kontrol et.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
           
            if (txtKullanici.Text == "admin" && txtSifre.Text == "1234")
            {
                MessageBox.Show("Giriş Başarılı!");

                //Ana Menü formuna geçiş (Daha oluşturmadık, hata verebilir, şimdilik yorum satırı yapabilirsin)
                FrmAnaMenu anaMenu = new FrmAnaMenu();
                anaMenu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}