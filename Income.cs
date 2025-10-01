using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    class Income :BaseClass
    {
        public DateTime date { get; set; }
        public string Source { get;set;  }
        public int amount { get;set; }

        public bool isLegally {  get; set; }
        public override string ToString()
        { 
            return $"Дата:{date.ToShortDateString()} источник:{Source} сумма:{amount} законно:{isLegally}";
        }
        public override BaseClass ReadStrObj(string str)
        {
            string[] parts = str.Split();
            int indexNow = 1;
            date = DateTime.ParseExact(parts[indexNow], "yyyy.MM.dd", CultureInfo.InvariantCulture);
            indexNow++;
            string source = "";
            while (!parts[indexNow].EndsWith("\"") && indexNow < parts.Length)
            {
                source += parts[indexNow] + " ";
                indexNow++;
            }
            if (indexNow < parts.Length)
            {
                source += parts[indexNow];
                indexNow++;
            }
            Source = source.Trim('"');
            if (indexNow < parts.Length)
            {
                amount = int.Parse(parts[indexNow]);
            }
            indexNow++;
            if (parts[indexNow] == "true")
                isLegally = true;
            else isLegally = false;
            return this;

        }
    }

}
