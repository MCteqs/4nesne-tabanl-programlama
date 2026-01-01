using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_4_ybs_2023
{
    class calisan
    {
        protected string ad;
        protected double maas;
        
        public void BilgiGir(string a,double m)
        {
            ad = a;
            maas = m;
        }

        protected void MaasArttir(double oran)
        {
            maas += maas * oran / 100;
        }

        public void Yazdir()
        {
            Console.WriteLine("Ad: " + ad);
            Console.WriteLine("Maaş: " + maas);
        }

    }
}
