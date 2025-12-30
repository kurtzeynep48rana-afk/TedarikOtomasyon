using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TedarikOtomasyonu
{
   
    public class Tedarikci : TemelVarlik, IKontrol
    {
       
        private string _firmaAdi;
        public string FirmaAdi
        {
            get { return _firmaAdi; }
            set { _firmaAdi = value.ToUpper(); }
        }

        public string YetkiliKisi { get; set; }
        public string Telefon { get; set; }
        public string Mail { get; set; }
        public string Adres { get; set; }

        public override string BilgiGetir()
        {
            return $"{FirmaAdi} - Yetkili: {YetkiliKisi}";
        }

        public bool VerileriKontrolEt()
        {
            
            if (string.IsNullOrEmpty(FirmaAdi) || string.IsNullOrEmpty(YetkiliKisi))
            {
                return false;
            }
            return true;
        }
    }
}