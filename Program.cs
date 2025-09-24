using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    class Program
    {
        private static string[] DeliteNameOfObject(int countWords, string[] strings)
        {
            string[] workStrings = new string[strings.Length - countWords];
            for (int i = 0; i < workStrings.Length; i++)
            {
                workStrings[i] = strings[countWords];
                countWords++;
            }
            return workStrings;
        }
        private static string ParseInformation(string str)
        {
            string[] workString = str.Split();


            if (workString[0].Trim() == "Компания:")
                return ParseBuisness(DeliteNameOfObject(1, workString)).ToString();

            else if (workString[0].Trim() == "Типизированные" && workString[1] == "доходы:")
                return ParseTypedIncome(DeliteNameOfObject(2, workString)).ToString();

            else
                return ParseIncome(DeliteNameOfObject(1, workString)).ToString();
        }
        private static Income ParseIncome(string[] parts)
        {
            int indexNow = 0;

            var info = new Income();
            info.date = DateTime.ParseExact(parts[indexNow], "yyyy.MM.dd", CultureInfo.InvariantCulture);

            indexNow++;
            string source = "";

            while (indexNow<parts.Length&&!parts[indexNow].EndsWith("\""))
            {
                source += parts[indexNow] + " ";
                indexNow++;
            }
            if (indexNow < parts.Length)
            {
                source += parts[indexNow];
                indexNow++;
            }
            info.source = source.Trim('"');
            info.amount = int.Parse(parts[indexNow]);
            indexNow++;
            if(parts[indexNow]=="true")
                info.isLegally = true;
            else info.isLegally = false;

            return info;
        }
        private static Buisness ParseBuisness(string[] parts)
        {
            var info = new Buisness();
            int indexNow = 0;
            string source = "";
            while (!parts[indexNow].EndsWith("\""))
            {
                source += parts[indexNow] + " ";
                indexNow++;
            }
            source += " " + parts[indexNow];
            info.Name = source.Trim('"');
            indexNow++;
            info.CountEmployers = int.Parse(parts[indexNow]);
            return info;
        }
        public static Buisness MaxCountEmployers(Buisness[] buisnesses)
        {
            Buisness buisnessMax = new Buisness();
            buisnessMax = buisnesses[0];
            foreach (var buisness in buisnesses)
            {
                if (buisness.CountEmployers > buisnessMax.CountEmployers)
                {
                    buisnessMax.CountEmployers= buisness.CountEmployers;
                    buisnessMax = buisness;
                }
            }
            return buisnessMax;
        }
        private static string[] Validation(string str)
        {
            string[] strings = new string[str.Split(':').Length];
            string[] words = str.Split();

            int index = 0;
            for (int i = 0; i < words.Length; i++)
            {
                if (strings[index] == null)
                    strings[index] = "";

                if (((words[i].EndsWith(":") && (words[i] != "доходы:")) || words[i] == "Типизированные"))
                {
                    index++;
                }
                strings[index] += words[i] + " ";
            }

            return strings.Where(s => !string.IsNullOrEmpty(s)).ToArray();


        }
        private static TypedIncome ParseTypedIncome(string[] parts)
        {
            var info = new TypedIncome();
            int indexNow = 0;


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

            info.Type = source.Trim('"');



            if (indexNow < parts.Length)
            {
                List<string> incomePartsList = new List<string>();

                for (int i = indexNow; i < parts.Length; i++)
                {

                    incomePartsList.Add(parts[i]);
                }

                info.Incoming = ParseIncome(incomePartsList.ToArray());

            }
            return info;
        }

        static void Main(string[] args)
        {
            string someString = "Доход: 2025.06.12 \"Министерство Образования\" 2000 true " +
                "Компания: \"Министерство Образования\" 150 " +
                "Типизированные доходы: \"Постоянный\" 2025.09.18 \"Хогвартс\" 15000 false ";

            string[] strings = Validation(someString);
            foreach (var str in strings)
                if (str != null)
                    Console.WriteLine(ParseInformation(str));

            Console.ReadKey();
        }
    }
}
