using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    public class BaseClass
    {
        public virtual BaseClass ReadStrObj(string str)
        {
            string[] words = str.Split();
            BaseClass obj = null;
            if (words[0].Trim() == "Компания:")
                obj = new Buisness();
            else if (words[0].Trim() == "Типизированные" && words[1].Trim() == "доходы:")
                obj = new TypedIncome();
            else if (words[0].Trim() == "Доход:")
                obj = new Income();
            obj.ReadStrObj(str);
            return obj;
            
        }
        
    }
}
