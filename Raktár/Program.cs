using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raktár
{
    public class Termék
    {
        protected string nev;
        private int ar;

        public Termék(string nev, int ar)
        {
            this.nev = nev;
            this.ar = ar;
        }
        public void Info()
        {
            Console.WriteLine($"A termékek neve: {nev}, ára: {ar} Ft");
        }
    }
    public class Élelmiszer : Termék
    { 
        private int lejaratSzam;

        public Élelmiszer(string nev, int ar, int lejaratSzam) : base(nev, ar)
        {
            this.lejaratSzam = lejaratSzam;
        }
        public bool  lejartE()
        {
            if (lejaratSzam < 10)
            {
                Console.WriteLine("A termék lejárt");
                return false;
            }
            return true;

        }

    }
    public class Raktár
    {
        private List<Termék> készlet;

        public Raktár()
        {
            készlet = new List<Termék>();
        }
        public void Hozzaad(Termék t)
        {
            if(t is Élelmiszer)
                if(((Élelmiszer)t).lejartE())
                    készlet.Add(t);
        }
        public void listazz()
        {
            foreach(Termék t in készlet)
            {
                t.Info();
            }
        }
        public void ÉlelmiszerList()
        {
            foreach(t is készlet)
            {
                if(t is Élelmiszer)
                {
                    t.Info();
                }
            }
        }

    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Termék a = new Termék("sajt", 1000);
            a.Info();
            Élelmiszer e = new Élelmiszer("tej", 350, 8);
            e.Info();
            e.lejartE();
            Raktár raktar = new Raktár();
            raktar.Hozzaad(new Élelmiszer("kifli",100,11));
            raktar.Hozzaad(a);
            raktar.listazz();
            Console.WriteLine('----');
            raktar.ÉlelmiszerList();
        }
    }
}
