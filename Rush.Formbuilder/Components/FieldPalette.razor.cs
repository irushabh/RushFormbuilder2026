using Microsoft.AspNetCore.Components;
using Rush.Formbuilder.Models;
using Rush.Formbuilder.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Components
{
    public partial class FieldPalette
    {
        [Inject] public FormBuilderService? Builder { get; set; }
        [Inject] public DragDropService? DragDrop { get; set; }

        private static readonly Dictionary<string, List<PaletteItem>> PaletteGroups = new()
        {
            ["Text Input"] = new()
        {
            new("T",  FieldType.Text,     "Text"),
            new("¶",  FieldType.Textarea, "Textarea"),
            new("#",  FieldType.Number,   "Number"),
            new("@",  FieldType.Email,    "Email"),
            new("*",  FieldType.Password, "Password"),
            new("☎",  FieldType.Tel,      "Phone"),
            new("🔗", FieldType.Url,      "URL"),
        },
            ["Date & Time"] = new()
        {
            new("📅", FieldType.Date,     "Date"),
            new("🕐", FieldType.DateTime, "Date & Time"),
            new("⏱",  FieldType.Time,     "Time"),
        },
            ["Choice"] = new()
        {
            new("☑", FieldType.Checkbox,    "Checkbox"),
            new("◉", FieldType.Radio,       "Radio"),
            new("▼", FieldType.Select,      "Dropdown"),
            new("≡", FieldType.MultiSelect, "Multi-Select"),
        },
            ["Media & Other"] = new()
        {
            new("📎", FieldType.File,   "File Upload"),
            new("⇔",  FieldType.Range,  "Range"),
            new("🎨", FieldType.Color,  "Color"),
            new("★",  FieldType.Rating, "Rating"),
        },
            ["Layout"] = new()
        {
            new("—", FieldType.Divider,   "Divider"),
            new("H", FieldType.Heading,   "Heading"),
            new("≡", FieldType.Paragraph, "Paragraph"),
        }
        };

        private record PaletteItem(string Icon, FieldType Type, string Label);
    }
}
