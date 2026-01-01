using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_12_ybs_2023
{
    class dolapTeslimati: ITeslimEdilebilir, IKonumlanabilir
    {

        public void hazirla()
        {
            Console.WriteLine("Dolaba teslim edilmek üzere paket hazırlanıyor...");
        }
        public void tasima()
        {
            Console.WriteLine("Dolaba teslim edilmek üzere paket taşınıyor...");
        }
        public void teslimEt()
        {
            Console.WriteLine("Paket dolaba teslim edildi.");
        }
        public void konumAyarla(string mesaj)
        {
            Console.WriteLine("Dolabın konumu ayarlandı: " + mesaj);
        }


    }
}
