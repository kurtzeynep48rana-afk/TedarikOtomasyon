using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using FireSharp.Response;

namespace TedarikOtomasyonu
{
    public partial class FrmTedarikciEkle : Form
    {
        public Tedarikci GuncellenecekKayit { get; set; }

        public FrmTedarikciEkle()
        {
            InitializeComponent();
        }

        private void FrmTedarikciEkle_Load(object sender, EventArgs e)
        {
            if (GuncellenecekKayit != null)
            {
                txtFirma.Text = GuncellenecekKayit.FirmaAdi;
                txtYetkili.Text = GuncellenecekKayit.YetkiliKisi;
                txtTelefon.Text = GuncellenecekKayit.Telefon;
                txtMail.Text = GuncellenecekKayit.Mail;
                txtAdres.Text = GuncellenecekKayit.Adres;

                btnKaydet.Text = "GÜNCELLE";
                this.Text = "Tedarikçi Güncelle";
            }
        }

        private async void btnKaydet_Click(object sender, EventArgs e)
        {
            Tedarikci t = new Tedarikci()
            {
                FirmaAdi = txtFirma.Text,
                YetkiliKisi = txtYetkili.Text,
                Telefon = txtTelefon.Text,
                Adres = txtAdres.Text,
                Mail = txtMail.Text,
                
            };

            // 2. SOYUTLAMA (Abstraction) BURADA!
            // Form üzerinde "TextBox boş mu?" diye kontrol etmiyoruz.
            // Sınıfa soruyoruz: "Kurallara uygun musun?" (IKontrol Interface'i çalışıyor)
            if (t.VerileriKontrolEt() == false)
            {
                MessageBox.Show("Lütfen Firma Adı ve Yetkili Kişi alanlarını doldurunuz!\n(Veri doğrulama başarısız oldu).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }


            if (GuncellenecekKayit == null)
            {
                var response = await FirebaseBaglanti.client.SetTaskAsync("Tedarikciler/" + t.Id, t);
                MessageBox.Show("Yeni tedarikçi sisteme işlendi.");
            }
            else
            {
                t.Id = GuncellenecekKayit.Id;
                t.KayitTarihi = GuncellenecekKayit.KayitTarihi; 

                await FirebaseBaglanti.client.UpdateTaskAsync("Tedarikciler/" + t.Id, t);
                MessageBox.Show("Kayıt başarıyla güncellendi.");
            }

            this.Close();

        }
    }
}