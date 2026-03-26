using Microsoft.AspNetCore.Components;
using Rush.Formbuilder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Components
{
    public partial class FieldEditor
    {
        [Parameter, EditorRequired] public FormField Field { get; set; } = default!;
        [Parameter] public EventCallback<FormField> OnUpdate { get; set; }
        [Parameter] public EventCallback<string> OnDelete { get; set; }
        [Parameter] public EventCallback<string> OnDuplicate { get; set; }

        private FormField Editable { get; set; } = new();

        private static readonly JsonSerializerOptions _jsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        protected override void OnParametersSet()
        {
            // Deep clone via JSON so edits don't mutate the source directly
            var json = JsonSerializer.Serialize(Field, _jsonOpts);
            Editable = JsonSerializer.Deserialize<FormField>(json, _jsonOpts)!;
        }

        private void Push() => OnUpdate.InvokeAsync(Editable);

        private void OnFullWidthChange(ChangeEventArgs e)
        {
            Editable.ColumnSpan = (bool)(e.Value ?? false) ? 2 : 1;
            Push();
        }

        private void OnLabelLayoutChange(ChangeEventArgs e)
        {
            if (Enum.TryParse<LabelLayout>(e.Value?.ToString(), out var layout))
            {
                Editable.LabelLayout = layout;
                Push();
            }
        }

        private void AddOption()
        {
            Editable.Options.Add(new SelectOption
            {
                Label = $"Option {Editable.Options.Count + 1}",
                Value = $"option{Editable.Options.Count + 1}"
            });
            Push();
        }

        private void RemoveOption(int idx)
        {
            Editable.Options.RemoveAt(idx);
            Push();
        }

        private static int? ParseNullableInt(object? val) =>
            int.TryParse(val?.ToString(), out var i) ? i : null;

        private static double? ParseNullableDouble(object? val) =>
            double.TryParse(val?.ToString(), out var d) ? d : null;
    }
}
