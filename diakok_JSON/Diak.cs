using System;
using System.Collections.Generic;
using System.Text;

namespace diakok_JSON
{
    public class Nev
    {
        public string keresztnev { get; set; }
        public string vezeteknev { get; set; }

        public override string ToString()
        {
            return vezeteknev + " " + keresztnev;
        }

        public Nev(string vezeteknev, string keresztnev)
        {
            this.vezeteknev = vezeteknev;
            this.keresztnev = keresztnev;
        }
    }

    internal class Diak
    {
        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }
        public string telefonTípus { get; set; }

        public Diak(
            Nev név,
            string telefonszám,
            string emailcím,
            int zsebpénz,
            string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }
    }
}