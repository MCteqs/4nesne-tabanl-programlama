using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_7_ybs_2023
{
    class kart
    {
        private string kartNo;
        private string sonKullanmaTarihi;
        private string cvv;
        private hesap bagliHesap;

        public void bilgiGir(string kartNo, string sonKullanmaTarihi, string cvv, hesap hesap)
        {
            this.kartNo = kartNo;
            this.sonKullanmaTarihi = sonKullanmaTarihi;
            this.cvv = cvv;
            this.bagliHesap = hesap;
        }

        public void kartBilgileriniYazdir()
        {
            if (kartNo.Length >= 4)
            {
                string maskeliKartNo = new string('*', kartNo.Length - 4) + kartNo.Substring(kartNo.Length - 4);
                Console.WriteLine("Kart Bilgileri:");
                Console.WriteLine($"Kart Numarası: {maskeliKartNo}");
                Console.WriteLine($"Son Kullanma Tarihi: {sonKullanmaTarihi}");
                Console.WriteLine($"CVV: ***");
            }
            else
            {
                Console.WriteLine("kart bilgisi yetersiz");
            }
        }

        public void nakitCek(double miktar)
        {
            if (miktar > 0 && bagliHesap != null)
            {
                bagliHesap.paraCek(miktar);
                Console.WriteLine($"{miktar} tutarında nakit çekildi.");
            }
            else
            {
                Console.WriteLine("Bağlı hesap bulunamadı.");
            }
        }

        public void alisverisYap(double tutar, string isyeri) 
        { 
            if(tutar > 0 && isyeri != null && bagliHesap != null) 
            { 
                bagliHesap.paraCek(tutar);
                Console.WriteLine($"{isyeri} adlı işyerinden {tutar} tutarında alışveriş yapıldı.");
            }
            else { Console.WriteLine("Alışveriş gerçekleştirilemedi. Lütfen bilgileri kontrol ediniz."); }             
        }
    }
}
