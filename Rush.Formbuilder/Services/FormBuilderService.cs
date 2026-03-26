using Rush.Formbuilder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Services
{
    public class FormBuilderService
    {
        private static readonly JsonSerializerOptions _opts = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public FormSchema Schema { get; private set; } = new();
        public event Action? OnChange;

        // ── Serialization ────────────────────────────────────────
        public string ToJson() => JsonSerializer.Serialize(Schema, _opts);

        public string ToResponseJson(FormResponse Response) => JsonSerializer.Serialize(Response, _opts);

        public void LoadFromJson(string json)
        {
            try
            {
                var schema = JsonSerializer.Deserialize<FormSchema>(json, _opts);
                if (schema != null)
                {
                    Schema = schema;
                    RebuildOrder();
                    Notify();
                }
            }
            catch { /* swallow on bad JSON */ }
        }

        // ── Schema meta ──────────────────────────────────────────
        public void SetTitle(string title) { Schema.Title = title; Notify(); }
        public void SetDescription(string? desc) { Schema.Description = desc; Notify(); }
        public void SetLayout(FormLayout layout) { Schema.Layout = layout; Notify(); }
        public void SetTheme(FormTheme theme) { Schema.Theme = theme; Notify(); }
        public void SetSubmitText(string text) { Schema.SubmitButtonText = text; Notify(); }

        // ── Field CRUD ───────────────────────────────────────────
        public FormField AddField(FieldType type, int? insertAtIndex = null)
        {
            var field = new FormField
            {
                Type = type,
                Label = GetDefaultLabel(type),
                Name = GenerateName(type),
                Order = insertAtIndex ?? Schema.Fields.Count,
                ColumnSpan = type is FieldType.Divider or FieldType.Heading or FieldType.Paragraph
                             or FieldType.Textarea or FieldType.MultiSelect ? 2 : 1
            };

            if (type == FieldType.Select || type == FieldType.Radio || type == FieldType.MultiSelect)
            {
                field.Options = new List<SelectOption>
            {
                new() { Label = "Option 1", Value = "option1" },
                new() { Label = "Option 2", Value = "option2" },
                new() { Label = "Option 3", Value = "option3" }
            };
            }

            if (insertAtIndex.HasValue)
            {
                Schema.Fields.Insert(insertAtIndex.Value, field);
                RebuildOrder();
            }
            else
            {
                field.Order = Schema.Fields.Count;
                Schema.Fields.Add(field);
            }

            Schema.UpdatedAt = DateTime.UtcNow;
            Notify();
            return field;
        }

        public void UpdateField(FormField updated)
        {
            var idx = Schema.Fields.FindIndex(f => f.Id == updated.Id);
            if (idx >= 0)
            {
                Schema.Fields[idx] = updated;
                Schema.UpdatedAt = DateTime.UtcNow;
                Notify();
            }
        }

        public void RemoveField(string fieldId)
        {
            Schema.Fields.RemoveAll(f => f.Id == fieldId);
            RebuildOrder();
            Schema.UpdatedAt = DateTime.UtcNow;
            Notify();
        }

        public void DuplicateField(string fieldId)
        {
            var src = Schema.Fields.FirstOrDefault(f => f.Id == fieldId);
            if (src == null) return;

            var clone = JsonSerializer.Deserialize<FormField>(
                JsonSerializer.Serialize(src, _opts), _opts)!;
            clone.Id = Guid.NewGuid().ToString("N")[..8];
            clone.Label = $"{clone.Label} (copy)";
            clone.Name = $"{clone.Name}_copy";

            var insertIdx = Schema.Fields.IndexOf(src) + 1;
            Schema.Fields.Insert(insertIdx, clone);
            RebuildOrder();
            Schema.UpdatedAt = DateTime.UtcNow;
            Notify();
        }

        // ── Drag & drop reorder ──────────────────────────────────
        public void MoveField(string fieldId, int newIndex)
        {
            var field = Schema.Fields.FirstOrDefault(f => f.Id == fieldId);
            if (field == null) return;

            Schema.Fields.Remove(field);
            newIndex = Math.Clamp(newIndex, 0, Schema.Fields.Count);
            Schema.Fields.Insert(newIndex, field);
            RebuildOrder();
            Schema.UpdatedAt = DateTime.UtcNow;
            Notify();
        }

        public void ReorderFields(List<string> orderedIds)
        {
            var reordered = orderedIds
                .Select(id => Schema.Fields.FirstOrDefault(f => f.Id == id))
                .Where(f => f != null)
                .Cast<FormField>()
                .ToList();

            // include any not in the list (safety)
            foreach (var f in Schema.Fields.Where(f => !orderedIds.Contains(f.Id)))
                reordered.Add(f);

            Schema.Fields = reordered;
            RebuildOrder();
            Schema.UpdatedAt = DateTime.UtcNow;
            Notify();
        }

        // ── Reset ────────────────────────────────────────────────
        public void Reset()
        {
            Schema = new FormSchema();
            Notify();
        }

        // ── Helpers ──────────────────────────────────────────────
        private void RebuildOrder()
        {
            for (var i = 0; i < Schema.Fields.Count; i++)
                Schema.Fields[i].Order = i;
        }

        private void Notify()
        {
            OnChange?.Invoke();
        }

        private static string GetDefaultLabel(FieldType type) => type switch
        {
            FieldType.Text => "Text Field",
            FieldType.Textarea => "Textarea",
            FieldType.Number => "Number",
            FieldType.Email => "Email Address",
            FieldType.Password => "Password",
            FieldType.Tel => "Phone Number",
            FieldType.Url => "Website URL",
            FieldType.Date => "Date",
            FieldType.DateTime => "Date & Time",
            FieldType.Time => "Time",
            FieldType.Checkbox => "Checkbox",
            FieldType.Radio => "Radio Group",
            FieldType.Select => "Dropdown",
            FieldType.MultiSelect => "Multi-Select",
            FieldType.File => "File Upload",
            FieldType.Range => "Range Slider",
            FieldType.Color => "Color Picker",
            FieldType.Rating => "Star Rating",
            FieldType.Divider => "Divider",
            FieldType.Heading => "Section Heading",
            FieldType.Paragraph => "Paragraph Text",
            _ => "Field"
        };

        private string GenerateName(FieldType type)
        {
            var count = Schema.Fields.Count(f => f.Type == type) + 1;
            var baseName = type.ToString().ToLower();
            return $"{baseName}_{count}";
        }
    }
}
