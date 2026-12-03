using System;
using System.Collections.Generic;
using System.Text;

namespace KonferenciaBerles
{
    internal class Teremberles
    {
        public string CegNev {get;set;}
        public string TeremTipus { get; set; }
        public int BereltOrak { get; set; }
        public int ResztevokSzama { get; set; }
        public bool KaveSzunet { get; set; }



        public Teremberles(string sor)
        {
            string[] darabol=sor.Split(';');
            CegNev = darabol[0];
            TeremTipus = darabol[1];
            BereltOrak=int.Parse(darabol[2]);
            ResztevokSzama=int.Parse(darabol[3]);
            KaveSzunet=bool.Parse(darabol[4]);
        }
        public int FizetendoOsszeg()
        {
            int ossz = 0;
            int os = 0;
            if (TeremTipus == "KISTEREM")
            {
                ossz = 12000 * BereltOrak;
            }
            else if(TeremTipus == "NAGYTEREM")
            {
                ossz = 25000 * BereltOrak;
            }
            if (KaveSzunet == true)
            {
                os=ossz + (1800 * ResztevokSzama);
            }
            else if(KaveSzunet == false)
            {
                os=ossz;
            }
            double lear = 0;
            if (BereltOrak >= 6)
            {
                lear = os * 0.90;
            }
            else
            {
                lear = os;
            }

            return (int)lear;
        }
        public override string ToString()
        {
            string ivh = "";
            if (KaveSzunet == true)
            {
                ivh = "Kávészünettel";
            }
            else
            {
                ivh = "Kávészünet nélül";
            }
            return $"{CegNev} ({TeremTipus}): {BereltOrak} óra, {ResztevokSzama} fő [{ivh}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }

    }
}
