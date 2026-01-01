using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_4_ybs_2023
{
    class cihaz
    {
        public string marka = "Samsung";
        protected int pil = 50;

        protected void PilArttir(int miktar)
        {
            pil += miktar;

            if(pil > 100)
                pil = 100;
        }

        public void BilgiGoster()
        {
            Console.WriteLine("Marka: " + marka);
            Console.WriteLine("Pil:%" + pil);
        }
    }
}
