using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_6_ybs_2023
{
    class oyuncu
    {

        internal string ad;
        internal int seviye;
        internal int saglik;
        internal string sinif;
        internal silah aktifSilah;

        public void bilgiGir(string ad, int seviye, int saglik, string sinif, silah silah)
        {
            this.ad = ad;
            this.seviye = seviye;
            this.saglik = saglik;
            this.sinif = sinif;
            this.aktifSilah = silah;
        }

        public void yazdir()
        {
            Console.WriteLine("Oyuncu Adı: " + ad);
            Console.WriteLine("Seviye: " + seviye);
            Console.WriteLine("Sağlık: " + saglik);
            Console.WriteLine("Sınıf: " + sinif);
            Console.WriteLine("Aktif Silah Bilgileri:" aktifSilah);
            aktifSilah.yazdir();
        }

        public void saldir() 
        { 
        
            aktifSilah.hasarHesapla(seviye);

        }

    }
}
