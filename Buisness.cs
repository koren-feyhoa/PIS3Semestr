using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    internal class Buisness
    {
        public string Name {  get; set; }
        public int CountEmployers {  get; set; }

        public override string ToString()
        {
            return $"Название компании: {Name}, Количество сотрудников: {CountEmployers}";
        }
    }
}
