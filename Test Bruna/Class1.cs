using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;

namespace Test_Bruna
{
    public static class Admin
    {
        public static void SaveBill(string podatci)
        {
            using (StreamWriter sw = new StreamWriter("bills.txt", true))
            {
                sw.WriteLine(podatci);
                sw.Close();
            }
        }

        public static List<string> SearchByCategoryOrNote(string kriterij)
        {
            List<string> rezultati = new List<string>();
            if (File.Exists("bills.txt"))
            {
                StreamReader sr = new StreamReader("bills.txt");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] dijelovi = line.Split(' ');
                    if (string.Equals(dijelovi[0], kriterij) == true || string.Equals(dijelovi[4], kriterij) == true)
                    {
                        rezultati.Add(line);
                    }
                }
                sr.Close();

            }
            return rezultati;
        }

        public static List<string> GetAllAsStrings()
        {
            List<string> podatci = new List<string>();
            if (File.Exists("bills.txt"))
            {
                StreamReader sr = new StreamReader("bills.txt");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    podatci.Add(line);
                }
                sr.Close();
            }
            return podatci;
        }

        public static List<string> GetCountByCategory()
        {
            List<string> statistika = new List<string>();
            int voda = 0, struja = 0, internet = 0, mobitel = 0, najam = 0, ostalo = 0;
            if (File.Exists("bills.txt"))
            {
                StreamReader sr = new StreamReader("bills.txt");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] dijelovi = line.Split(' ');
                    string podatak = dijelovi[0];
                    if (podatak == "Voda")
                    {
                        voda++;
                    }
                    else if (podatak == "Struja")
                    {
                        struja++;
                    }
                    else if (podatak == "Internet")
                    {
                        internet++;
                    }
                    else if (podatak == "Mobitel")
                    {
                        mobitel++;
                    }
                    else if (podatak == "Najam")
                    {
                        najam++;
                    }
                    else if (podatak == "Ostalo")
                    {
                        ostalo++;
                    }
                }
            }
            voda.ToString();
            struja.ToString();
            internet.ToString();
            mobitel.ToString();
            najam.ToString();
            ostalo.ToString();

            statistika.Add("Voda: " + voda);
            statistika.Add("Struja: " + struja);
            statistika.Add("Internet: " + internet);
            statistika.Add("Mobitel: " + mobitel);
            statistika.Add("Najam: " + najam);
            statistika.Add("Ostalo: " + ostalo);
            return statistika;

        }

        public static List<bill> LoadBills()
        {
            List<bill> bills = new List<bill>();
            StreamReader sr = new StreamReader("bills.txt");
            string linija;
            while((linija= sr.ReadLine()) != null)
            {
               string[] dijelovi = linija.Split(' ');
                bill b = new bill
                {
                    kategorija = dijelovi[0],
                    iznos = double.Parse(dijelovi[1]),
                    datumdospijeća = DateTime.Parse(dijelovi[2]),
                    placeno = double.Parse(dijelovi[3]),
                    napomena = dijelovi[4]
                };
                bills.Add(b);
            }
            sr.Close();
            return bills;

        } 
         
    }
          
}
