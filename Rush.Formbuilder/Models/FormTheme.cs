using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Models
{
    public class FormTheme
    {
        public string Name { get; set; } = "Default";
        public string PrimaryColor { get; set; } = "#4F46E5";
        public string BackgroundColor { get; set; } = "#FFFFFF";
        public string SurfaceColor { get; set; } = "#F9FAFB";
        public string TextColor { get; set; } = "#111827";
        public string BorderColor { get; set; } = "#D1D5DB";
        public string LabelColor { get; set; } = "#374151";
        public string ErrorColor { get; set; } = "#DC2626";
        public string SuccessColor { get; set; } = "#16A34A";
        public string BorderRadius { get; set; } = "6px";
        public string FontSize { get; set; } = "14px";
        public string InputPadding { get; set; } = "8px 12px";
        public string FontFamily { get; set; } = "Inter, system-ui, sans-serif";
    }
}
