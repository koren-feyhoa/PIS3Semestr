using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    class Income
    {
        public DateTime date { get; set; }
        public string source { get;set;  }
        public int amount { get;set; }

        public bool isLegally {  get; set; }
        public override string ToString()
        { 
            return $"Дата:{date.ToShortDateString()} источник:{source} сумма:{amount} законно:{isLegally}";
        }
    }

}
