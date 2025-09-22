using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    internal class TypedIncome
    {
        public string Type { get; set; }
        public Income Incoming { get; set; }

        public override string ToString()
        {
            return $"Тип доходов:{Type} {Incoming}";
        }
    }
}
