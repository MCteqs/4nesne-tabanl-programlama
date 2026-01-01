using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_6_ybs_2023
{
    class silah
    {

        internal string isim;
        internal int hasar;
        internal double agirlik;
        internal int seviyeGereksinimi;
        internal string tur;

        public void bilgiGir(string isim, int hasar, double agirlik, int seviyeGereksinimi, string tur)
        {
            this.isim = isim;
            this.hasar = hasar;
            this.agirlik = agirlik;
            this.seviyeGereksinimi = seviyeGereksinimi;
            this.tur = tur;
        }

        public void yazdir()
        {
            Console.WriteLine("Silah İsmi: " + isim);
            Console.WriteLine("Hasar: " + hasar);
            Console.WriteLine("Ağırlık: " + agirlik);
            Console.WriteLine("Seviye Gereksinimi: " + seviyeGereksinimi);
            Console.WriteLine("Tür: " + tur);
        }
        public int hasarHesapla(int oyuncuSeviyesi)        
        {
            if (oyuncuSeviyesi>seviyeGereksinimi) 
            {
                
                Console.WriteLine("Verilen Hasar: " + (hasar * 2));
                return hasar * 2;
            }
            else { return hasar; }            
        }


    }
}
