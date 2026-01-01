using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_11_ybs_2023
{
    abstract class telefon
    {

        public string marka;
        public string model;
        public string imei;

        public string Imei
        {
            get { return imei; }
            set { imei = value.ToUpper(); }
        }

        //somut metodu bu kısımda tanımladık (bu bir implementasyonlu metottur.)
        public void mesajGonder(string numara, string mesaj)
        {
            Console.WriteLine("{0} nolu telefona '{1}' mesajı gönderildi.", numara, mesaj);
        }

        //soyut metodu bu kısımda tanımladık. (bu bir implementasyonsuz metottur.)

        public abstract void aramaYap(string numara);


    }
}
