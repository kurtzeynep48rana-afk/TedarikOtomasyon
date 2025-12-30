using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TedarikOtomasyonu
{
    public abstract class TemelVarlik
    {
        public string Id { get; set; }
        public DateTime KayitTarihi { get; set; }

        public TemelVarlik()
        {
            Id = Guid.NewGuid().ToString(); // Benzersiz rastgele ID oluşturur
            KayitTarihi = DateTime.Now;     
        }

        public virtual string BilgiGetir()
        {
            return "ID: " + Id;
        }
    }
}