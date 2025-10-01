using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    internal class Buisness : BaseClass
    {
        public string Name {  get; set; }
        public int CountEmployers {  get; set; }

        public override string ToString()
        {
            return $"Название компании: {Name}, Количество сотрудников: {CountEmployers}";
        }
        public override BaseClass ReadStrObj(string str)
        {
            string[] parts = str.Split();
            int indexNow = 1;
            string source = "";
            while (indexNow < parts.Length && !parts[indexNow].EndsWith("\""))
            {
                source += parts[indexNow] + " ";
                indexNow++;
            }
            if (indexNow < parts.Length)
            {
                source += parts[indexNow];
                indexNow++;
            }
            Name = parts[indexNow];
            if (indexNow < parts.Length)
            {
                CountEmployers = int.Parse(parts[indexNow]);
            }
            return this;
        }
    }
}
