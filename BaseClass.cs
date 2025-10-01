using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    internal class BaseClass
    {
        public virtual BaseClass ReadStrObj(string str)
        {
            BaseClass obj = null;
            string[] words = str.Split();
            if (words[0].Trim() == "Компания:")
                obj = new Buisness();
            else if (words[1].Trim() == "Типизированные" && words[1] == "доходы:")
                obj = new TypedIncome();
            else
                obj = new Income();
            obj.ReadStrObj(str);
            return obj;
            
        }
    }
}
