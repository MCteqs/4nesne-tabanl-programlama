using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_7_ybs_2023
{
    class Program
    {
        static void Main(string[] args)
        {

            hesap hesap1 = new hesap();
            hesap1.bilgiGirisi("1234567890", 5000, "Vadesiz");

            hesap hesap2 = new hesap();
            hesap2.bilgiGirisi("0987654321", 3000, "Vadeli");

            hesap hesap3 = new hesap();
            hesap3.bilgiGirisi("1122334455", 7000, "Vadesiz");

            musteri musteri1 = new musteri();
            musteri1.bilgiGir("Murat Kılınç", "12345678990", hesap1);

            musteri musteri2 = new musteri();
            musteri2.bilgiGir("Ayşe Demir", "39876543210", hesap2);

            kart kart1 = new kart();
            kart1.bilgiGir("4111222233334444", "12/25", "123", hesap1);

            kart1.kartBilgileriniYazdir();
            kart1.nakitCek(1000);
            kart1.alisverisYap(500, "Teknosa");  

            hesap1.islemGecmisiniGoster();

            //musteri1.paraTransferi(2000, hesap2);
            //musteri1.paraTransferi(500, hesap3);
            //musteri1.paraTransferi(300, hesap2);
            //hesap1.islemGecmisiniGoster();


            //musteri1.yazdir();
            //musteri2.yazdir();

            //musteri1.paraTransferi(1000, hesap2);

            //musteri1.yazdir();
            //musteri2.yazdir();

        }
    }
}
