using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_3_ybs_2023
{
    class Bilgisayar
    {
        public string marka;
        public int ram;
        public int depolama;

        public void yazdir()
        {
            Console.WriteLine("Bilgisayar Özellikleri");
            Console.WriteLine("----------------------");
            Console.WriteLine("Marka: " + marka);
            Console.WriteLine("Ram: " + ram + " GB");
            Console.WriteLine("Depolama: " + depolama + " GB");
            Console.WriteLine("----------------------");
        }

        public void RamGuncelle(int yeniRam)
        {
            ram = yeniRam;
            Console.WriteLine("Ram guncellendi. Yeni Ram: " + ram + " GB");
        }

        public void DepolamaGuncelle(int miktar)
        {
            depolama += miktar;
            Console.WriteLine("Depolama guncellendi. Yeni Depolama: " + depolama + " GB");
        }
    }
}
