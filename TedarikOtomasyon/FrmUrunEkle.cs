using System;
using System.Collections.Generic; // Dictionary için gerekli
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp.Response;
using Newtonsoft.Json; // Veriyi parçalamak için gerekli

namespace TedarikOtomasyonu
{
    public partial class FrmUrunEkle : Form
    {
        public Urun GuncellenecekUrun { get; set; }

        public FrmUrunEkle()
        {
            InitializeComponent();
        }

        private async void FrmUrunEkle_Load(object sender, EventArgs e)
        {
            // 1. ÖNCE TEDARİKÇİLERİ GETİR Kİ LİSTE DOLSUN
            await TedarikcileriGetir();

            // 2. GÜNCELLEME İSE KUTULARI DOLDUR
            if (GuncellenecekUrun != null)
            {
                txtUrunAdi.Text = GuncellenecekUrun.UrunAdi;
                txtMarka.Text = GuncellenecekUrun.Marka;
                txtKategori.Text = GuncellenecekUrun.Kategori;
                txtFiyat.Text = GuncellenecekUrun.Fiyat.ToString();
                txtStok.Text = GuncellenecekUrun.StokAdedi.ToString();

                // Kayıtlı tedarikçiyi combobox'ta seçili hale getir
                cmbTedarikci.Text = GuncellenecekUrun.TedarikciAdi;

                btnKaydet.Text = "GÜNCELLE";
            }
        }

        // Tedarikçileri Firebase'den çekip ComboBox'a dolduran metot
        private async Task TedarikcileriGetir()
        {
            try
            {
                FirebaseResponse response = await FirebaseBaglanti.client.GetTaskAsync("Tedarikciler");

                if (response.Body != "null")
                {
                    // Gelen veriyi Sözlük yapısına çeviriyoruz (Tedarikci sınıfın olduğunu varsayıyorum)
                    var data = JsonConvert.DeserializeObject<Dictionary<string, Tedarikci>>(response.Body);

                    cmbTedarikci.Items.Clear();
                    foreach (var item in data)
                    {
                        // Tedarikci sınıfında 'FirmaAdi' veya 'Ad' ne kullandıysan onu yaz
                        cmbTedarikci.Items.Add(item.Value.FirmaAdi);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tedarikçiler yüklenemedi: " + ex.Message);
            }
        }

        private async void btnKaydet_Click(object sender, EventArgs e)
        {

            Urun u = new Urun()
            {
                Id = GuncellenecekUrun != null ? GuncellenecekUrun.Id : Guid.NewGuid().ToString(),

                UrunAdi = txtUrunAdi.Text,
                Marka = txtMarka.Text,
                Kategori = txtKategori.Text,
                Fiyat = double.TryParse(txtFiyat.Text, out double f) ? f : 0,
                StokAdedi = int.TryParse(txtStok.Text, out int s) ? s : 0,

                TedarikciAdi = cmbTedarikci.Text
            };

            if (u.VerileriKontrolEt() == false || string.IsNullOrEmpty(cmbTedarikci.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun ve bir tedarikçi seçin!");
                return;
            }
            if (GuncellenecekUrun == null)
            {
                u.KayitTarihi = DateTime.Now; 
                await FirebaseBaglanti.client.SetTaskAsync("Urunler/" + u.Id, u);
                MessageBox.Show("Ürün ve Tedarikçisi Eklendi");
            }
            else
            {
                
                u.KayitTarihi = GuncellenecekUrun.KayitTarihi;
                await FirebaseBaglanti.client.UpdateTaskAsync("Urunler/" + u.Id, u);
                MessageBox.Show("Ürün Güncellendi");
            }

            this.Close();
           
        }


    }
}