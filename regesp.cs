using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Tpist
{
    internal class regesp
    {
        public List<string> Filtra(List<string> studenti, string input)
        {
            List<string> filtrati = new List<string>();

         
            foreach (string s in studenti)
            {
                if (s.ToLower().Contains(input.ToLower()))
                {
                    Console.WriteLine("[PRIORITÀ 1 USATA]");
                    filtrati.Add(s);
                }
            }
            if (filtrati.Count > 0)
                return filtrati;

            filtrati.Clear();
            string gruppo = "(" + Regex.Escape(input) + ")";

            foreach (string s in studenti)
            {
                if (Regex.IsMatch(s, gruppo, RegexOptions.IgnoreCase))
                {
                    Console.WriteLine("[PRIORITÀ 2 USATA]");
                    filtrati.Add(s);
                }
            }
            if (filtrati.Count > 0)
                return filtrati;


            filtrati.Clear();
            char min = char.MaxValue;
            char max = char.MinValue;

            foreach (char c in input.ToLower())
            {
                if (c < min) min = c;
                if (c > max) max = c;
            }

            string range = "[" + min + "-" + max + min.ToString().ToUpper() + "-" + max.ToString().ToUpper() + " ]+";

            foreach (string s in studenti)
            {
                if (Regex.IsMatch(s, range))
                {
                    Console.WriteLine("[PRIORITÀ 3 USATA]");
                    filtrati.Add(s);
                }
            }

            return filtrati;
        }
    }
}