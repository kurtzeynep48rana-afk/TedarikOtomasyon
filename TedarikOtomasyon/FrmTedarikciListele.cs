using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;

using System.Windows.Forms;
using FireSharp.Response;
using Newtonsoft.Json;

namespace TedarikOtomasyonu
{
    public partial class FrmTedarikciListele : Form
    {
        List<Tedarikci> TumListe = new List<Tedarikci>();
        public FrmTedarikciListele()
        {
            InitializeComponent();
            
            this.Load += FrmTedarikciListele_Load;
        }

        private void FrmTedarikciListele_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private async void ListeyiYenile()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            try
            {
                FirebaseResponse response = await FirebaseBaglanti.client.GetTaskAsync("Tedarikciler");

                if (response.Body == "null")
                {
                    MessageBox.Show("Veritabanı şu an boş, lütfen ekleme yap.");
                    return;
                }

                var data = JsonConvert.DeserializeObject<Dictionary<string, Tedarikci>>(response.Body);
                List<Tedarikci> liste = new List<Tedarikci>();

                foreach (var item in data)
                {
                    var tedarikci = item.Value;
                    tedarikci.Id = item.Key; 
                    liste.Add(tedarikci);
                }
               
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = liste;

                
                if (dataGridView1.Columns["Id"] != null)
                    dataGridView1.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + ex.Message);
            }
        }

        // --- BUTONLARIN ---
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Tedarikci secilen = (Tedarikci)dataGridView1.CurrentRow.DataBoundItem;
                FrmTedarikciEkle frm = new FrmTedarikciEkle();
                frm.GuncellenecekKayit = secilen;
                frm.ShowDialog();
                ListeyiYenile(); // Güncelleme bitince listeyi tazele
            }
            else
            {
                MessageBox.Show("Seçim yapmadınız.");
            }
        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Tedarikci secilen = (Tedarikci)dataGridView1.CurrentRow.DataBoundItem;
                DialogResult cevap = MessageBox.Show(secilen.FirmaAdi + " silinsin mi?", "Onay", MessageBoxButtons.YesNo);

                if (cevap == DialogResult.Yes)
                {
                    await FirebaseBaglanti.client.DeleteTaskAsync("Tedarikciler/" + secilen.Id);
                    ListeyiYenile();
                }
            }
            else
            {
                MessageBox.Show("Seçim yapmadınız.");
            }
        }

        private void btnDetay_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Tedarikci secilen = (Tedarikci)dataGridView1.CurrentRow.DataBoundItem;
                FrmTedarikciDetay detay = new FrmTedarikciDetay();
                detay.GelenTedarikci = secilen;
                detay.ShowDialog();
            }
            else
            {
                MessageBox.Show("Seçim yapmadınız.");
            }
        }

        

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtArama.Text))
            {
                dataGridView1.DataSource = TumListe;
            }
            else
            {
                // Kutu doluysa, Firma Adında VEYA Yetkili Adında arama yap
                // ToLower() kullanıyoruz ki büyük-küçük harf sorunu olmasın.
                var aranan = txtArama.Text.ToLower();

                var filtrelenmisListe = TumListe.Where(x =>
                    x.FirmaAdi.ToLower().Contains(aranan) ||
                    x.YetkiliKisi.ToLower().Contains(aranan)
                ).ToList();

                dataGridView1.DataSource = filtrelenmisListe;
            }
        }
    }
}