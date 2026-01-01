using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_5_ybs_2023
{
    class ElektrikliArac:arac
    {
        private int batarya = 50;
        public void sarjet(int HedefYuzde)
        {
            for (int i=batarya; i<=HedefYuzde; i+=10) 
            {
                batarya=i;
                Console.WriteLine("Batarya şarj durumu: " + batarya + "%");
                if (batarya >= 100)
                {
                    batarya = 100;
                    Console.WriteLine("Batarya tam şarj oldu.");
                    break;
                }

            }
        }
        public void eAracBilgiYazdir()
        {
            Yazdir();
            Console.WriteLine("Batarya Durumu: " + batarya + "%");
        }
    }
}
