using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_6_ybs_2023
{
    class Program
    {
        static void Main(string[] args)
        {

            silah silah1 = new silah();
            silah1.bilgiGir("Elendil", 50, 3.5, 2, "Kılıç");

            silah silah2 = new silah();
            silah2.bilgiGir("Ok", 40, 2.0, 3, "Ok");

            oyuncu oyuncu1 = new oyuncu();
            oyuncu1.bilgiGir("Aragorn", 4, 100, "Savaşçı", silah1);

            oyuncu oyuncu2 = new oyuncu();
            oyuncu2.bilgiGir("Legolas", 5, 90, "Okçu", silah2);

            oyuncu1.yazdir();
            Console.WriteLine("----------------");
            oyuncu2.yazdir();
            Console.WriteLine("----------------");
            oyuncu1.saldir();


        }
    }
}
