using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafta_4_ybs_2023
{
    class bilgisayar: cihaz
    {

        public void SarjEt(int miktar)
        {
            PilArttir(miktar);
        }

        public void DurumYazdir()
        {
            BilgiGoster();
        }

    }
}
