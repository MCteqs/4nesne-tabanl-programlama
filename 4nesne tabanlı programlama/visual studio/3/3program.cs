using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_3_ybs_2023
{
    class Program
    {
        static void Main(string[] args)
        {

            //araba araba1 = new araba();

            //araba1.hiz = 100;
            //araba1.vites = 3;
            //araba1.renk = "Kirmizi";
            //araba1.model = "2020";
            //araba1.marka = "Toyota";

            //Console.WriteLine("Araba Özellikleri");
            //Console.WriteLine("----------------------");
            //Console.WriteLine("Marka: " + araba1.marka);
            //Console.WriteLine("Model: " + araba1.model);
            //Console.WriteLine("Renk: " + araba1.renk);
            //Console.WriteLine("Hiz: " + araba1.hiz);
            //Console.WriteLine("Vites: " + araba1.vites);
            //Console.WriteLine("----------------------");

            //araba1.hizlan(20);
            //araba1.yavasla(50);
            //araba1.vitesDegistir(4);

            //Bilgisayar pc1 = new Bilgisayar();

            //pc1.marka = "Monster";
            //pc1.ram = 16;
            //pc1.depolama = 512;

            //pc1.yazdir();
            //pc1.RamGuncelle(32);
            //pc1.DepolamaGuncelle(256);


            kitap kitap1= new kitap();
            kitap1.kitapadi = "Suç ve Ceza";
            kitap1.yazar = "Dostoyevski";
            kitap1.sayfaSayisi = 430;
            kitap1.yazdir();
            kitap1.sayfaekle(20);
            kitap1.yazarguncelle("Fyodor Dostoyevski");
        }
    }
}
