using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_12_ybs_2023
{
    class subedenTeslim: IKonumlanabilir
    {
        public void konumAyarla(string mesaj)
        {
            Console.WriteLine("Şubenin konumu ayarlandı: " + mesaj);
        }
    }
}
