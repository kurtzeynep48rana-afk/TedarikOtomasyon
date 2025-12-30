using System;
using System.Windows.Forms;

namespace TedarikOtomasyonu
{
    public partial class FrmTedarikciDetay : Form
    {
        public Tedarikci GelenTedarikci { get; set; }

        public FrmTedarikciDetay()
        {
            InitializeComponent();
            // Bu satır kodu zorla çalıştırır, bağlantı kopmasını engeller.
            this.Load += FrmTedarikciDetay_Load;
        }

        private void FrmTedarikciDetay_Load(object sender, EventArgs e)
        {
            if (GelenTedarikci != null)
            {
                try
                {
                    // 1. lblBaslik -> FİRMA ADI (Büyük Başlık)
                    lblBaslik.Text = GelenTedarikci.FirmaAdi;

                    // 2. lblBilgi -> YETKİLİ KİŞİ (Alt Başlık)
                    lblBilgi.Text = "Yetkili Sorumlu: " + GelenTedarikci.YetkiliKisi;

                    // -------------------------------------------------------

                    // 3. textBox1 -> DETAYLI RAPOR (Hepsi Alt Alta)
                    // (Tasarımda bu kutunun Multiline özelliğini True yapmalısın)
                    string rapor = "";
                    rapor += "--- FİRMA KİMLİK KARTI ---" + Environment.NewLine;
                    rapor += "ID Numarası  : " + GelenTedarikci.Id + Environment.NewLine;
                    rapor += "Firma Ünvanı : " + GelenTedarikci.FirmaAdi + Environment.NewLine;
                    rapor += "İletişim Tel : " + GelenTedarikci.Telefon + Environment.NewLine;
                    rapor += "Kayıt Tarihi : " + GelenTedarikci.KayitTarihi; // Varsa
                    rapor += "Adres  : " + GelenTedarikci.Adres + Environment.NewLine;
                    rapor += "Mail : " + GelenTedarikci.Mail + Environment.NewLine;

                    textBox1.Text = rapor;

                    // -------------------------------------------------------

                    // 4. textBox2 -> OOP METOD ÇIKTISI (Kısa Özet)
                    // Tedarikci.cs içindeki 'BilgiGetir' metodunu çağırıyoruz.
                    textBox2.Text = GelenTedarikci.BilgiGetir();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bir hata oluştu: " + ex.Message);
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}