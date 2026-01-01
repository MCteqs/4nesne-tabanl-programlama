using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_12_ybs_2023
{
    class whatsapp: IDuyuru
    {

        public void mesajGonder(string mesaj)
        {
            Console.WriteLine("WHATSAPP ile gönderilen mesaj: " + mesaj);
        }

    }
}
