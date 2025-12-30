using FireSharp.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data; 
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TedarikOtomasyonu
{
    public partial class FrmUrunler : Form
    {
        public FrmUrunler()
        {
            InitializeComponent();
        }

        private async void FrmUrunler_Load(object sender, EventArgs e)
        {
            await UrunleriListele();
        }

        private async Task UrunleriListele()
        {
            
            dgwUrunler.DataSource = null;
            dgwUrunler.Rows.Clear();

            try
            {
                
                FirebaseResponse response = await FirebaseBaglanti.client.GetTaskAsync("Urunler");

                if (response.Body == "null") return; 

                var dict = JsonConvert.DeserializeObject<Dictionary<string, Urun>>(response.Body);

                DataTable tablo = new DataTable();
                tablo.Columns.Add("ID");
                tablo.Columns.Add("Ürün Adı");
                tablo.Columns.Add("Marka");
                tablo.Columns.Add("Kategori");
                tablo.Columns.Add("Stok", typeof(int));
                tablo.Columns.Add("Fiyat", typeof(double));
                tablo.Columns.Add("Tedarikçi");

                
                foreach (var item in dict)
                {
                    tablo.Rows.Add(
                        item.Value.Id,         
                        item.Value.UrunAdi,     
                        item.Value.Marka,       
                        item.Value.Kategori,    
                        item.Value.StokAdedi,   
                        item.Value.Fiyat,       
                        item.Value.TedarikciAdi 
                    );
                }

                
                dgwUrunler.DataSource = tablo;
                if (dgwUrunler.Columns["Id"] != null)
                    dgwUrunler.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme Hatası: " + ex.Message);
            }
        }
        private async void dgwUrunler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow satir = dgwUrunler.Rows[e.RowIndex];


                Urun secilenUrun = new Urun();

                secilenUrun.Id = satir.Cells["ID"].Value.ToString();
                secilenUrun.UrunAdi = satir.Cells["Ürün Adı"].Value.ToString();
                secilenUrun.Marka = satir.Cells["Marka"].Value.ToString();
                secilenUrun.Kategori = satir.Cells["Kategori"].Value.ToString();

                secilenUrun.StokAdedi = Convert.ToInt32(satir.Cells["Stok"].Value);
                secilenUrun.Fiyat = Convert.ToDouble(satir.Cells["Fiyat"].Value);
                secilenUrun.TedarikciAdi = satir.Cells["Tedarikçi"].Value.ToString();

                FrmUrunEkle frm = new FrmUrunEkle();

                frm.GuncellenecekUrun = secilenUrun;

                frm.ShowDialog();

                await UrunleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seçim hatası: " + ex.Message);
            }
        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            if (dgwUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek ürünü seçin.");
                return;
            }

            DialogResult onay = MessageBox.Show("Bu ürünü silmek istediğinizden emin misiniz?", "Ürün Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    string id = dgwUrunler.SelectedRows[0].Cells["ID"].Value.ToString();

                    await FirebaseBaglanti.client.DeleteTaskAsync("Urunler/" + id);

                    MessageBox.Show("Ürün silindi.");

                    await UrunleriListele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi başarısız: " + ex.Message);
                }
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            DataTable tablo = (DataTable)dgwUrunler.DataSource;
            if (tablo != null)
            {
                tablo.DefaultView.RowFilter = string.Format("[Ürün Adı] LIKE '%{0}%' OR [Tedarikçi] LIKE '%{0}%'", txtArama.Text);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {

        }
    }
}