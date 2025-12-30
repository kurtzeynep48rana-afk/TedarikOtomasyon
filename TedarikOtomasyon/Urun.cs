using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedarikOtomasyonu // Namespace adına dikkat! (Sonunda 'u' var mı?)
{
    // DİKKAT 1: ', IKontrol' yazmazsan hata verir!
    // Bu, "Ben VerileriKontrolEt metodunu barındırıyorum" sözüdür.
    public class Urun : TemelVarlik, IKontrol
    {
        public string UrunAdi { get; set; }
        public string Marka { get; set; }
        public string Kategori { get; set; }
        public double Fiyat { get; set; }
        public int StokAdedi { get; set; }
        public string TedarikciAdi { get; set; }
        public override string BilgiGetir()
        {
            return $"{Marka} {UrunAdi} - {Fiyat} TL";
        }
        public bool VerileriKontrolEt()
        {
            if (string.IsNullOrEmpty(UrunAdi) || Fiyat < 0)
            {
                return false;
            }
            return true;
        }
    }
}