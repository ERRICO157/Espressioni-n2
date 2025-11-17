using System;
using System.Collections.Generic;

namespace Tpist
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> studenti = new List<string>()
            {
                "Matteo Parmiciaoli",
                "Luca Ciaone",
                "Luigi Macioni",
                "Claudio Rossi",
                "Gino Ricci",
                "Gino Belli",
                "Marco Aioli",
                "Alessia Conti",
                "Rita Mori"
            };

            Console.WriteLine("Inserisci filtro:");
            string input = Console.ReadLine();

            regesp r = new regesp();
            List<string> filtrati = r.Filtra(studenti, input);

            Console.WriteLine("\nStudenti filtrati:");
            foreach (string s in filtrati)
                Console.WriteLine(s);

            // estrazione semplice
            List<string> estratti = Estrai(filtrati, 3);

            Console.WriteLine("\nEstratti:");
            foreach (string s in estratti)
                Console.WriteLine(s);

            Console.ReadKey();
        }

        static List<string> Estrai(List<string> lista, int quanti)
        {
            List<string> risultato = new List<string>();
            Random rnd = new Random();

            if (lista.Count <= quanti)
                return lista;

            while (risultato.Count < quanti)
            {
                int index = rnd.Next(0, lista.Count);
                if (!risultato.Contains(lista[index]))
                    risultato.Add(lista[index]);
            }

            return risultato;
        }
    }
}
