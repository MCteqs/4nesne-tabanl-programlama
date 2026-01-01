using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_4_ybs_2023
{
    class Program
    {
        static void Main(string[] args)
        {
            //bilgisayar pc1 = new bilgisayar();

            //pc1.marka = "Asus";
            //pc1.DurumYazdir();

            //pc1.SarjEt(30);
            //pc1.DurumYazdir();

            yonetici yonetici = new yonetici();
            yonetici.BilgiGir("Ali", 5000);
            yonetici.departman = "IT";
            yonetici.ekipSayisi = 5;
            yonetici.YoneticiBilgiYazdir();
            yonetici.ZamYap(10);
            yonetici.YoneticiBilgiYazdir();
        }
    }
}
