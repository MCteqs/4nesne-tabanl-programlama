using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_4_ybs_2023
{
    class yonetici: calisan
    {
        public string departman;
        public int ekipSayisi;

        public void ZamYap(double oran)
        {
            MaasArttir(oran);
        }

        public void YoneticiBilgiYazdir()
        {
            Yazdir();
            Console.WriteLine("Departman: " + departman);
            Console.WriteLine("Ekip Sayısı: " + ekipSayisi);
        }
    }
}
