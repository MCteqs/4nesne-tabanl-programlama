using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_5_ybs_2023
{
    class motor
    {

        internal int beygirGucu;
        internal string yakitTuru;
        internal double hacim;

        public void MotorBilgisiGir(int bg, string yt, double h)
        {
            beygirGucu = bg;
            yakitTuru = yt;
            hacim = h;
        }
        public void MotorYazdir() 
        { 
            Console.WriteLine("Beygir Gücü: " + beygirGucu);
            Console.WriteLine("Yakıt Türü: " + yakitTuru);
            Console.WriteLine("Hacim: " + hacim);

        }

    }
}
