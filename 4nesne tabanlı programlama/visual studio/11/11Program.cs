using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_11_ybs_2023
{
    class Program
    {
        static void Main(string[] args)
        {

            akilliTelefon aTelefon = new akilliTelefon();
            aTelefon.marka = "Samsung";
            aTelefon.model = "Galaxy S21";
            aTelefon.Imei = "murat123456789012345";
            aTelefon.IsletimSistemi = "Android";
            aTelefon.Ram = 8;
            aTelefon.DahiliHafiza = 128;
            aTelefon.KameraCozunurlugu = -64;
            aTelefon.bilgiGoster();
            aTelefon.aramaYap("5551234567");

        }
    }
}
