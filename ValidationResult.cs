using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIS_3_semestr_1_pr
{
    public class ValidationResult
    {
        public List<string> Errors { get; } = new List<string>();
        public bool IsValid => Errors.Count == 0;

        public void AddError(string error) => Errors.Add(error);

        public override string ToString()
            => IsValid ? "OK" : string.Join("\n", Errors);
    }
}
