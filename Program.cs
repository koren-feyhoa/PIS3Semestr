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
        
        static void Main(string[] args)
        {
            string allInformation = "";
            string inputString = "";
            string inputInformation = "";
            while (inputString!="0")
            {
                Console.WriteLine("1. Добавить объект\n" +
                    "2. Вывести все объекты\n" +
                    "3. Выход\n");
                inputString = Console.ReadLine();
                switch (inputString)
                {
                    case "1":
                        Console.WriteLine("Введите тип объекта и его данные в виде:\n" +
                            "Доход: гггг.мм.дд \"Источник дохода\" [сумма]\n" +
                            "Компания: \"Название компании\" [число сотрудников]\n" +
                            "Типизированные доходы: \"Тип дохода\" Доход: гггг.мм.дд \"Источник дохода\" [сумма]\n"
                            );
                        inputInformation =Console.ReadLine();
                        Validation validation = new Validation();
                        var errors = validation.ValidationInput(inputInformation);
                        if (errors.IsValid)
                        {
                            allInformation += inputInformation;
                            Console.WriteLine("Успешно! Объект добавлен");
                            BaseClass baseClass = new BaseClass();
                            baseClass.ReadStrObj(inputInformation);
                        }
                        else
                        {
                            Console.WriteLine("Возникли следующие ошибки:/");
                            Console.WriteLine(errors);
                            break;
                        }
                            break;
                   
                    case "2":
                        Parsing parsing = new Parsing();
                        BaseClass baseClass2 = new BaseClass();
                        foreach (string str in parsing.ParsingAllInformation(allInformation))
                            Console.WriteLine(baseClass2.ReadStrObj(str));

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
