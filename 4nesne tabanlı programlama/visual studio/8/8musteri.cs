using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_7_ybs_2023
{
    class musteri
    {

        private string adSoyad;
        private string tcKimlik;
        private hesap aktifHesap;

        public void bilgiGir(string adSoyad, string tcKimlik, hesap hesap) 
        {
            this.adSoyad = adSoyad;
            this.tcKimlik = tcKimlik;
            this.aktifHesap = hesap;
        }

        public void yazdir()
        {
            Console.WriteLine($"Müşteri Adı Soyadı: {adSoyad}");
            Console.WriteLine($"TC Kimlik Numarası: {tcKimlik}");
            Console.WriteLine("Hesap Bilgileri:");
            aktifHesap.yazdir();
            Console.WriteLine();
        }

        public void paraTransferi(double miktar, hesap hedefHesap) 
        {

            if (miktar > 0 && aktifHesap != null && hedefHesap != null ) 
            {

                aktifHesap.paraCek(miktar);
                hedefHesap.paraYatir(miktar);
                Console.WriteLine($"{miktar} tutarında para transferi gerçekleştirildi.");
            }
            else
            {
                Console.WriteLine("Para transferi gerçekleştirilemedi. Lütfen bilgileri kontrol ediniz.");
            }
        
        
        }




    }
}
