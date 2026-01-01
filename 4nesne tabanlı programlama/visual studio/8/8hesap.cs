using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_7_ybs_2023
{
    class hesap
    {

        private string hesapNo;
        private double bakiye;
        private string hesapTuru;
        private List<string> islemGecmisi = new List<string>();

        public void bilgiGirisi(string hesapNo, double bakiye, string hesapTuru)
        {
            this.hesapNo = hesapNo;
            this.bakiye = bakiye;
            this.hesapTuru = hesapTuru;
        }

        public void paraYatir(double miktar)
        {
            if (miktar > 0) 
            { 
                bakiye += miktar;
                //Console.WriteLine($" mevcut bakiyenize {miktar} kadar para yatırıldı.");
                islemGecmisi.Add($"Yatırılan Tutar: {miktar}, Yeni Bakiye: {bakiye} İşlem Tarihi: {DateTime.Now}");
            }
            else
            {
                Console.WriteLine("Lütfen geçerli bir miktar giriniz.");
            }
        }

        public void paraCek(double miktar)
        {
            if (miktar > 0 && miktar <= bakiye)
            {
                bakiye -= miktar;
                //Console.WriteLine($"mevcut bakiyenizden {miktar} kadar para çekildi.");
                islemGecmisi.Add($"Çekilen Tutar: {miktar}, Yeni Bakiye: {bakiye} İşlem Tarihi: {DateTime.Now}");
            }
            else
            {
                Console.WriteLine("Yetersiz bakiye veya geçersiz miktar.");
            }
        }
        private string maskeliHesapNo()
        {
            if (hesapNo.Length >= 4)
            {
                return new string('*', hesapNo.Length - 4) + hesapNo.Substring(hesapNo.Length - 4);
            }
            else
            {
                return hesapNo;
            }
        }
        public void yazdir()
        {
            Console.WriteLine("Hesap Numarası: " + maskeliHesapNo());
            Console.WriteLine("Hesap Türü: " + hesapTuru);
            Console.WriteLine("Bakiye: " + bakiye);
        }

        public void islemGecmisiniGoster() 
        {
            Console.WriteLine("İşlem Geçmişi:");
            foreach (var islem in islemGecmisi)
            {
                Console.WriteLine(islem);
            }

        }

    }
}
