using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_5_ybs_2023
{
    class arac
    {
        protected string marka;
        protected string model;
        protected int hiz;
        protected string renk;
        protected int yil;

        public void BilgiGir(string  m, string mod, int h, string r, int y)
        {
            marka = m;
            model = mod;
            hiz = h;
            renk = r;
            yil = y;
        }
        public void Yazdir()
        {
            Console.WriteLine("Marka: " + marka);
            Console.WriteLine("Model: " + model);
            Console.WriteLine("Hız: " + hiz);
            Console.WriteLine("Renk: " + renk);
            Console.WriteLine("Yıl: " + yil);
        }

    }
   
}
