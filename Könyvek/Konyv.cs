using System;
using System.Collections.Generic;
using System.Text;

namespace Könyvek
{
    public class Szoveglista : List<string>
    {
        // A DataGrid a cellába a lista ToString()-jét írja, ezért ez kell ide.
        public override string ToString()
        {
            return string.Join(", ", this);
        }
    }
    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public override string ToString()
        {
            return nev + " (" + kiadas_ev + ")";
        }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }
    }
    internal class Konyv
    {
        /*
        "cim": "A gyűrűk ura",
        "szerzok": ["J.R.R. Tolkien"],
        "kiado": { "nev": "Európa", "kiadas_ev": 1954, "orszag": "Magyarország" },
        "oldalszam": 1178,
        "kategoriak": ["Fantasy", "Kaland"],
        "ar": 12990,
        "elkeszult": true
        */

        public string cim { get; set; }
        public Szoveglista szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public Szoveglista kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        public Konyv(string cim, Szoveglista szerzok, Kiado kiado, int oldalszam, Szoveglista kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
    }
    internal class Konyvlista
    {
        // A json gyökere egy objektum, ebben van a "konyvtar" tömb.
        public List<Konyv> konyvtar { get; set; } = new List<Konyv>();
    }
}
