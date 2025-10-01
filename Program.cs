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
        static void Main(string[] args)
        {
            /*string someString = "Доход: 2025.06.12 \"Министерство Образования\" 2000 " +
                "Компания: \"Министерство Образования\" 150 " +
                "Типизированные доходы: \"Постоянный\" 2025.09.18 \"Хогвартс\" 15000 ";

            string[] strings = Validation(someString);
            foreach (var str in strings)
                if (str != null)
                    Console.WriteLine(ParseInformation(str));
            */
            string inputString = "";
            string inputInformation = "";
            while (inputString!="0")
            {
                Console.WriteLine("1. Добавить доходы\n" +
                    "2. Добавить типизированные доходы\n" +
                    "3. Добавить компанию\n" +
                    "4. Вывести все доходы, типизированные доходы, компании\n" +
                    "5. Выход\n");
                inputString = Console.ReadLine();
                
                switch (inputString)
                {
                    case "1":
                        inputInformation = inputInformation + "Доход: " ;
                        Console.WriteLine("Введите дату в виде \"гггг.мм.дд\": ");
                        inputInformation +=Console.ReadLine()+" ";              
                        Console.WriteLine("Введите источник дохода: ");
                        inputInformation += "\""+Console.ReadLine()+"\" ";
                        Console.WriteLine("Введите сумму: ");
                        inputInformation += Console.ReadLine() + " ";
                        break;
                    case "2":
                        inputInformation = inputInformation + "Типизированные доходы: ";
                        Console.WriteLine("Введите тип дохода: ");
                        inputInformation += "\"" +Console.ReadLine()+ "\" ";
                        Console.WriteLine("Введите дату в виде \"гггг.мм.дд\":");
                        inputInformation += Console.ReadLine() + " ";
                        Console.WriteLine("Введите источник дохода: ");
                        inputInformation += "\""+Console.ReadLine() + "\" ";
                        Console.WriteLine("Введите сумму: ");
                        inputInformation += Console.ReadLine() + " ";
                        break;
                    case "3":
                        inputInformation = inputInformation + "Компания: ";
                        Console.WriteLine("Введите название компании: ");
                        inputInformation += "\"" + Console.ReadLine() + "\" ";
                        Console.WriteLine("Введите количетсво сотрудников:");
                        inputInformation += Console.ReadLine() + " ";
                       
                        break;
                    case "4":
                        string[] newArrayStrings = Validation(inputInformation);
                        foreach (string newString in newArrayStrings)
                            if (newString != null)
                            {
                                BaseClass baseClass = new BaseClass();
                                Console.WriteLine(baseClass.ReadStrObj(newString));

                                //Console.WriteLine(ParseInformation(newString));
                            }
                        break;
                    case "5":
                        inputString = "0";
                        break;
                    default:
                        Console.WriteLine("Ошибка. Попробуйте ввести значение от 1 до 5");
                        break;

                    }
            }

            Console.ReadKey();
        }
    }
}
