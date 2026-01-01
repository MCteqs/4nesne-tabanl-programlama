using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_11_ybs_2023
{
    class akilliTelefon: telefon
    {
        private string isletimSistemi;
        private int ram;
        private int dahiliHafiza;
        private int kameraCozunurlugu;
        public string IsletimSistemi
        {
            get { return isletimSistemi; }
            set { isletimSistemi = value.ToLower(); }
        }
        public int Ram
        {
            get { return ram; }
            set { ram = Math.Abs(value); }
        }
        public int DahiliHafiza
        {
            get { return dahiliHafiza; }
            set { dahiliHafiza = Math.Abs(value); }
        }
        public int KameraCozunurlugu
        {
            get { return kameraCozunurlugu; }
            set { kameraCozunurlugu = Math.Abs(value); }
        }

        public override void aramaYap(string numara)
        {
            Console.WriteLine("{0} nolu telefona görüntülü bir arama yapıldı.", numara);
        }

        public void bilgiGoster()
        {
            Console.WriteLine("Marka: {0}", marka);
            Console.WriteLine("Model: {0}", model);
            Console.WriteLine("IMEI: {0}", imei);
            Console.WriteLine("İşletim Sistemi: {0}", isletimSistemi);
            Console.WriteLine("RAM: {0} GB", Ram);
            Console.WriteLine("Dahili Hafıza: {0} GB", dahiliHafiza);
            Console.WriteLine("Kamera Çözünürlüğü: {0} MP", kameraCozunurlugu);
        }

    }
}
