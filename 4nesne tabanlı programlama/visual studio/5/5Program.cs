using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_5_ybs_2023
{
    class Program
    {
        static void Main(string[] args)
        {
            //ElektrikliArac eArac = new ElektrikliArac();
            //eArac.BilgiGir("Tesla", "Model S", 250, "Kırmızı", 2022);
            //eArac.sarjet(80);
            //eArac.eAracBilgiYazdir();


            motor motor1 = new motor();
            motor1.MotorBilgisiGir(150, "Benzin", 2.0);
            motor1.MotorYazdir();
        }
    }
}
