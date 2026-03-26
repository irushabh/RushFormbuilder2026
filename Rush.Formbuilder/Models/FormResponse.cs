using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Models
{
    public class FormResponse
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];

        /// <summary>ID of the FormSchema this response belongs to.</summary>
        public string FormId { get; set; } = string.Empty;

        /// <summary>Title of the form at time of submission.</summary>
        public string FormTitle { get; set; } = string.Empty;

        /// <summary>UTC timestamp of submission.</summary>
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        /// <summary>
        /// Field values keyed by FormField.Id.
        /// Values are always strings; consumers parse as needed.
        /// </summary>
        public Dictionary<string, string> Values { get; set; } = new();

        /// <summary>Optional metadata (browser, user, session, etc.).</summary>
        public Dictionary<string, string> Metadata { get; set; } = new();
    }
}
