using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_13_ybs_2023
{

    public delegate void siparisIslemi(string mesaj); 

    class Program
    {
        public static void mutfagaBildirim(string mesaj)
        {
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.WriteLine("Mutfak bildirimi: " + mesaj);
            Console.ResetColor();
        }
        public static void musteriyeBildirim(string mesaj)
        {
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine("Müşteri bildirimi: " + mesaj);
            Console.ResetColor();
        }
        public static void kasayaBildirim(string mesaj)
        {
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Kasa bildirimi: " + mesaj);
            Console.ResetColor();
        }
        static void Main(string[] args)
        {

            //tekil delegate örneği

            Console.WriteLine("Tekil Delegate Örneği:");
            siparisIslemi tekildelegate = mutfagaBildirim;
            mutfagaBildirim("Siparişiniz alındı, mutfağa iletiliyor.");
            Console.WriteLine();

            // multi cast delegate örneği (çoklu delegate)
            Console.WriteLine("Multi cast delegate örneği (çoklu delegate)");
            siparisIslemi multiDelegate = mutfagaBildirim;
            multiDelegate += musteriyeBildirim;
            multiDelegate += kasayaBildirim;
            multiDelegate("Siparişiniz hazırlanıyor.");
            Console.WriteLine();

            // generic delegate'ler

            // action delegate örneği
            Action<string> actionDelegateOrnegi = tesekkurMesajiGonder;
            actionDelegateOrnegi("Siparişiniz için teşekkür ederiz!");

            //func delegate örneği
            Func<double, double, double> funcDelegateOrnegi = hesaplaToplam;
            double toplam = funcDelegateOrnegi(100, 18);
            Console.WriteLine("Toplam: " + toplam );

            //predicate delegate örneği siparişin hazıro lup olmadığını kontrol ettiriyoruz bu kısımda
            Predicate<string> predicateDelegateOrnegi = siparisHazir;
            bool hazirMi = predicateDelegateOrnegi("hazır");
            Console.WriteLine("Sipariş hazır mı? " + hazirMi);

            // anonim delegate örneği

            siparisIslemi teslimat = delegate (string mesaj)
            {
                Console.WriteLine();
                Console.BackgroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine("Teslimat bildirimi: " + mesaj);
                Console.ResetColor();
            };
            teslimat("Siparişiniz teslim edildi.");



        }

        static void tesekkurMesajiGonder(string mesaj)
        {
            Console.WriteLine();
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Teşekkür Mesajı: " + mesaj);
            Console.ResetColor();
        }

        static double hesaplaToplam(double tutar, double kdv)
        {
            return tutar + (tutar * kdv / 100);
        }

        static bool siparisHazir(string durum) 
        {            
            if(durum == "hazır")
            {
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
