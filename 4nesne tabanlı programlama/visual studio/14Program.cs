using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_14_ybs_2023
{
    public delegate void cihazKontrol(string cihazAdi);
    class Program
    {
        static void Main(string[] args)
        {

            //single delegate örneği
            Console.WriteLine("Single Delegate Örneği:");
            Console.WriteLine("-------------------------");
            cihazKontrol tekliDelegate = isiklariAc;
            tekliDelegate("Salon");

            //multicast delegate örneği
            Console.WriteLine("Multi cast (Çoklu delegate örneği)");
            Console.WriteLine("-------------------------");
            cihazKontrol cokluDelegate = isiklariAc;
            cokluDelegate += klimayiCalistir;
            cokluDelegate += alarmiKur;
            cokluDelegate("Yatak Odası");

            //action delegate örneği
            Console.WriteLine("Action Delegate Örneği:");
            Console.WriteLine("-------------------------");
            Action<int> ilkAction = sicaklikGuncelle;
            ilkAction(22);

            //func delegate örneği
            Console.WriteLine("Func Delegate Örneği:");
            Console.WriteLine("-------------------------");
            Func<double, double> ilkFunc = faturaHesapla;
            double toplamFatura = ilkFunc(150);
            Console.WriteLine($"Toplam Fatura: {toplamFatura} TL");

            //predicate delegate örneği
            Console.WriteLine("Predicate Delegate Örneği:");
            Console.WriteLine("-------------------------");
            Predicate<int> ilkPredicate = parolaDogruMu;
            bool sonuc = ilkPredicate(1234);
            Console.WriteLine($"Parola doğru mu? {sonuc}");

            //anonim delegate örneği
            Console.WriteLine("Anonim Delegate Örneği:");
            Console.WriteLine("-------------------------");
            cihazKontrol anonimDelegate = delegate (string cihazAdi)
            {
                Console.WriteLine();
                Console.BackgroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"{cihazAdi} log kayıtları veritabanına kayıt edildi.");
                Console.ResetColor();
            };
            anonimDelegate("Güvenlik Kamerası");


        }

        static void isiklariAc(string cihazAdi)
        {
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"{cihazAdi} ışıkları açıldı.");
            Console.ResetColor();
        }

        static void klimayiCalistir(string cihazAdi)
        {
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.DarkBlue;      
            Console.WriteLine($"{cihazAdi} klima çalıştırıldı.");
            Console.ResetColor();
        }
        static void alarmiKur(string cihazAdi)
        {
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"{cihazAdi} alarm kuruldu.");
            Console.ResetColor();
        }

        static void sicaklikGuncelle(int derece)
        {
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"Sıcaklık {derece} derece olarak güncellendi.");
            Console.ResetColor();
        }

        static double faturaHesapla(double elektrikTuketimi)
        {
            return elektrikTuketimi + (elektrikTuketimi * 0.2);
        }

        static bool parolaDogruMu(int parola)
        {
            return parola == 1234;
        }


    }
}
