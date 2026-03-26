using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Models
{
    public class FormSchema
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
        public string Title { get; set; } = "Untitled Form";
        public string? Description { get; set; }
        public FormLayout Layout { get; set; } = FormLayout.TwoColumn;
        public FormTheme Theme { get; set; } = new();
        public List<FormField> Fields { get; set; } = new();
        public string SubmitButtonText { get; set; } = "Submit";
        public string? SubmitSuccessMessage { get; set; } = "Form submitted successfully!";
        public bool ShowFieldBorder { get; set; } = true;
        public bool ShowLabels { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
