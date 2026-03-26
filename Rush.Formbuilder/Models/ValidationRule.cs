using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Models
{
    public class ValidationRule
    {
        public bool Required { get; set; }
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public double? Min { get; set; }
        public double? Max { get; set; }
        public string? Pattern { get; set; }
        public string? PatternMessage { get; set; }
        public string? CustomErrorMessage { get; set; }
    }
}
