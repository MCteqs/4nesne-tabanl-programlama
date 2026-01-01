using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_3_ybs_2023
{
    class kitap
    {


        public string kitapadi;
        public string yazar;
        public int sayfaSayisi;




        public void yazdir()
        {
            Console.WriteLine("Kitap Özellikleri");
            Console.WriteLine("----------------------");
            Console.WriteLine("Kitap Adi: " + kitapadi);
            Console.WriteLine("Yazar: " + yazar);
            Console.WriteLine("Sayfa Sayisi: " + sayfaSayisi);
            Console.WriteLine("----------------------");
        }
        public void sayfaekle(int miktar)
        {
            sayfaSayisi += miktar;
            Console.WriteLine("Sayfa eklendi. Yeni Sayfa Sayisi: " + sayfaSayisi);
        }
        public void yazarguncelle(string yeniYazar)
        {
            yazar = yeniYazar;
            Console.WriteLine("Yazar guncellendi. Yeni Yazar: " + yazar);
        }
    }
}
