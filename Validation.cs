using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    public class Validation
    {
        
        public ValidationResult ValidationInput(string str)
        {
            var result = new ValidationResult();

            if (string.IsNullOrEmpty(str))
                result.AddError("Пустая строка");
            var parts = str.Split(' ');
            if (parts[0] == "Доход:")
            {
                return ValidationIncome(str);
            }
            else if (parts[0] == "Компания:")
            {
                return ValidateBusiness(str);
            }
            else if (parts.Length > 1 && parts[0] == "Типизированные" && parts[1] == "доходы:")
            {
                return ValidateTypedIncome(str);
            }
            else
            {
                result.AddError($"Неизвестный тип объекта: {parts[0]}");
            }
            
            return result;


        }

        private ValidationResult ValidateTypedIncome(string input)
        {
            var result = new ValidationResult();
            string[] parts = input.Split(new[] { ' ' });


            if (parts.Length < 7)
            {
                result.AddError("Недостаточно данных для компании. Формат: Типизированные доходы: \"Тип дохода\" Доход: гггг.мм.дд \"Источник дохода\" [сумма]");
                return result;
            }
            int indexIncome=100;
            for(int i=0; i<parts.Length; i++)
                if (parts[i] == "Доход:")
                    indexIncome = i;
            try
            {
                ValidationIncome(input.Substring(indexIncome, parts.Length - indexIncome));
            }
            catch(Exception ex) 
            {
                result.AddError(ex.ToString());
            }
            return result;

        }

        private ValidationResult ValidateBusiness(string input)
        {
            var result = new ValidationResult();
            string[] parts = input.Split(new[] { ' ' });


            if (parts.Length <= 2)
            {
                result.AddError("Недостаточно данных для компании. Формат: Компания: \"Название компании\" [число сотрудников]");
                return result;
            }
            try
            {
                int.Parse(parts[parts.Length - 1]);
            }
            catch
            {
                result.AddError($"Некорректное число сотрудников: {parts[parts.Length - 1]}");
            }
            return result;
        }

        private ValidationResult ValidationIncome(string input)
        {
            var result = new ValidationResult();
            string[] parts = input.Split(new[] { ' ' });

            if (parts.Length <=3)
            {
                result.AddError("Недостаточно данных для дохода. Формат: Доход: гггг.мм.дд \"Источник\" сумма");
                return result;
            }

            try
            {
                DateTime.ParseExact(parts[1], "yyyy.MM.dd",
                  CultureInfo.InvariantCulture);
            }
            catch {
            
                result.AddError($"Некорректная дата: {parts[1]}. Формат: гггг.мм.дд");
            }

            try
            {
                int.Parse(parts[parts.Length - 1]);
            }
            catch
            {
                result.AddError($"Некорректная сумма: {parts[parts.Length - 1]}");
            }
            

            return result;
        }
    }
}
