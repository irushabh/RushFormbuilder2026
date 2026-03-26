using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Models
{
    public class FormField
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
        public FieldType Type { get; set; } = FieldType.Text;
        public string Label { get; set; } = "Field Label";
        public string Name { get; set; } = string.Empty;
        public string? Placeholder { get; set; }
        public string? DefaultValue { get; set; }
        public string? HelpText { get; set; }
        public int ColumnSpan { get; set; } = 1; // 1 = half width, 2 = full width
        public int Order { get; set; }
        public bool Hidden { get; set; }
        public bool ReadOnly { get; set; }
        public string? CssClass { get; set; }
        public string? IconClass { get; set; }
        public int? Rows { get; set; } // textarea
        public int? Step { get; set; } // range/number
        public string? Accept { get; set; } // file
        public bool Multiple { get; set; } // file/select
        public ValidationRule Validation { get; set; } = new();
        public List<SelectOption> Options { get; set; } = new();
        // Layout
        public LabelLayout LabelLayout { get; set; } = LabelLayout.TopBottom;
    }
}
