using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_12_ybs_2023
{
    class Program
    {
        static void Main(string[] args)
        {

            //sms sms1 = new sms();
            //eposta eposta1 = new eposta();
            //whatsapp whatsapp1 = new whatsapp();
            //string mesaj = "Bugün dersimizde interface konuştuk.";
            //sms1.mesajGonder(mesaj);
            //eposta1.mesajGonder(mesaj);
            //whatsapp1.mesajGonder(mesaj);

            kuryeTeslimati kurye1 = new kuryeTeslimati();
            kurye1.hazirla();
            kurye1.tasima();
            kurye1.teslimEt();
            kurye1.konumAyarla("İstanbul, Kadıköy");

            dolapTeslimati dolap1 = new dolapTeslimati();
            dolap1.hazirla();
            dolap1.tasima();
            dolap1.teslimEt();
            dolap1.konumAyarla("Ankara, Çankaya");

            subedenTeslim sube1 = new subedenTeslim();
            sube1.konumAyarla("İzmir, Konak");

        }
    }
}
