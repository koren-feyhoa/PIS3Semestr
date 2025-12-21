using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    internal class TypedIncome : BaseClass
    {
        public string Type { get; set; }
        public Income Incoming { get; set; }

        public override string ToString()
        {
            return $"Тип доходов:{Type} {Incoming}";
        }
        public override BaseClass ReadStrObj(string str)
        {
            string[] parts = str.Split();
            int indexNow = 2;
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
            Type = source;
            
            if (indexNow < parts.Length)
            {
                string infoForIncome = "";
                for (int i = indexNow; i < parts.Length; i++)
                {
                    infoForIncome += parts[i] + " ";
                }
                if (infoForIncome.Trim().StartsWith("Доход:"))
                {
                    Income income = new Income();
                    Incoming = (Income)income.ReadStrObj(infoForIncome.Trim());
                }
                else
                {
                    Console.WriteLine($"Ошибка: ожидался объект Income, получено: {infoForIncome}");
                }
            }
            
            return this;
        }
    }
}
