using Microsoft.AspNetCore.Components;
using Rush.Formbuilder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Components
{
    public partial class PreviewField
    {
        [Parameter, EditorRequired] public FormField Field { get; set; } = default!;
        [Parameter] public string Value { get; set; } = string.Empty;
        [Parameter] public string? Error { get; set; }
        [Parameter] public EventCallback<string> OnChange { get; set; }

        // ── Computed properties (no string literals in markup) ───
        private bool HasError => !string.IsNullOrWhiteSpace(Error);
        private bool IsChecked => Value == "true";
        private string RangeDisplay => string.IsNullOrEmpty(Value) ? "0" : Value;
        private string ParagraphText => string.IsNullOrWhiteSpace(Field.DefaultValue) ? Field.Label : Field.DefaultValue;
        private string SelectPlaceholder => string.IsNullOrWhiteSpace(Field.Placeholder) ? "Select..." : Field.Placeholder;

        private string WrapperClass => Field.LabelLayout == LabelLayout.SideBySide
                                        ? "fb-pf-side" : "fb-pf-top";

        private string InputClass => HasError ? "fb-pf-input fb-pf-input-err" : "fb-pf-input";
        private string FileDivClass => HasError ? "fb-pf-file fb-pf-input-err" : "fb-pf-file";

        private bool ShowTopLabel => Field.Type is not FieldType.Divider
                                                    and not FieldType.Heading
                                                    and not FieldType.Paragraph
                                                    and not FieldType.Checkbox;

        private string InputType => Field.Type switch
        {
            FieldType.Email => "email",
            FieldType.Password => "password",
            FieldType.Number => "number",
            FieldType.Tel => "tel",
            FieldType.Url => "url",
            FieldType.Date => "date",
            FieldType.DateTime => "datetime-local",
            FieldType.Time => "time",
            FieldType.Color => "color",
            _ => "text"
        };

        private string StarClass(int star) =>
            int.TryParse(Value, out var v) && v >= star
                ? "fb-pf-star fb-star-filled"
                : "fb-pf-star";

        // ── Event handlers ───────────────────────────────────────
        private Task OnTextInput(ChangeEventArgs e) => OnChange.InvokeAsync(e.Value?.ToString() ?? string.Empty);
        private Task OnSelectChange(ChangeEventArgs e) => OnChange.InvokeAsync(e.Value?.ToString() ?? string.Empty);
        private Task OnFileChange(ChangeEventArgs e) => OnChange.InvokeAsync("file-selected");

        private Task OnCheckboxChange(ChangeEventArgs e)
        {
            var isChecked = (bool)(e.Value ?? false);
            return OnChange.InvokeAsync(isChecked ? "true" : "false");
        }
    }
}
