using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_3_ybs_2023
{
    class araba
    {

        public int hiz;
        public int vites;
        public string renk;
        public string model;
        public string marka;

        public void hizlan(int artis)
        {
            hiz += artis;
            Console.WriteLine("Araba hizlaniyor. Yeni hiz: " + hiz);
        }
        public void yavasla(int azalis) 
        {
            hiz -= azalis;
            Console.WriteLine("Araba yavasliyor. Yeni hiz: " + hiz);
        }
        public void vitesDegistir(int yeniVites)
        {
            vites = yeniVites;
            Console.WriteLine("Vites degistirildi. Yeni vites: " + vites);
        }
    }
}
