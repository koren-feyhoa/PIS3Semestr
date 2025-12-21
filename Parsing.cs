using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    public class Parsing
    {
        public string[] ParsingAllInformation(string str)
        {
            string[] strings = new string[str.Split(':').Length];
            string[] words = str.Split();

            int index = 0;
            for (int i = 0; i < words.Length; i++)
            {
                if (strings[index] == null)
                    strings[index] = "";

                if ((words[i] == "Доход:" && (i == 0)) ||
                    words[i] == "Компания:" ||
                    words[i] == "Типизированные")
                {
                    if (!string.IsNullOrEmpty(strings[index].Trim()))
                    {
                        index++;
                        strings[index] = "";
                    }
                }

                strings[index] += words[i].Trim() + " ";
            }

            return strings.Where(s => !string.IsNullOrEmpty(s?.Trim())).Select(s => s.Trim()).ToArray();
        }
    }
}

