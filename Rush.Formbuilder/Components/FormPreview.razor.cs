using Microsoft.AspNetCore.Components;
using Rush.Formbuilder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Components
{
    public partial class FormPreview
    {
        [Parameter, EditorRequired] public FormSchema Schema { get; set; } = default!;

        // Normal submit mode
        [Parameter] public EventCallback<FormResponse> OnSubmit { get; set; }

        // Edit mode — pass the response to edit
        [Parameter] public FormResponse? EditingResponse { get; set; }
        [Parameter] public EventCallback<FormResponse> OnUpdate { get; set; }
        [Parameter] public EventCallback OnCancelEdit { get; set; }

        private Dictionary<string, string> _values = new();
        private Dictionary<string, string> _errors = new();
        private bool _submitted;

        private bool IsEditMode => EditingResponse != null;

        // ── Lifecycle ────────────────────────────────────────────
        protected override void OnParametersSet()
        {
            // Seed values from EditingResponse whenever it changes
            if (IsEditMode && EditingResponse != null)
            {
                _values = new Dictionary<string, string>(EditingResponse.Values);
                _errors.Clear();
                _submitted = false;
            }
            else if (!IsEditMode)
            {
                // Seed default values for fresh form
                foreach (var field in Schema.Fields)
                {
                    if (!_values.ContainsKey(field.Id) &&
                        !string.IsNullOrEmpty(field.DefaultValue))
                    {
                        _values[field.Id] = field.DefaultValue;
                    }
                }
            }
        }

        // ── Computed ─────────────────────────────────────────────
        private string ThemeCss =>
            $"--fb-primary:{Schema.Theme.PrimaryColor};" +
            $"--fb-bg:{Schema.Theme.BackgroundColor};" +
            $"--fb-surface:{Schema.Theme.SurfaceColor};" +
            $"--fb-text:{Schema.Theme.TextColor};" +
            $"--fb-border:{Schema.Theme.BorderColor};" +
            $"--fb-label:{Schema.Theme.LabelColor};" +
            $"--fb-error:{Schema.Theme.ErrorColor};" +
            $"--fb-radius:{Schema.Theme.BorderRadius};" +
            $"--fb-font-size:{Schema.Theme.FontSize};" +
            $"--fb-font:{Schema.Theme.FontFamily};";

        private string SubmitBtnStyle =>
            $"background:{Schema.Theme.PrimaryColor};border-radius:{Schema.Theme.BorderRadius};";

        private string GridClass =>
            Schema.Layout == FormLayout.TwoColumn
                ? "fb-preview-grid fb-preview-2col"
                : "fb-preview-grid fb-preview-1col";

        private string FieldWrapperClass(FormField f) =>
            f.ColumnSpan == 2 || Schema.Layout == FormLayout.OneColumn
                ? "fb-preview-col-full"
                : "fb-preview-col-half";

        private string GetValue(string id) =>
            _values.TryGetValue(id, out var v) ? v : string.Empty;

        private string GetError(string id) =>
            _errors.TryGetValue(id, out var e) ? e : string.Empty;

        // ── Handlers ─────────────────────────────────────────────
        private void HandleValueChange(string id, string val)
        {
            _values[id] = val;
            _errors.Remove(id);
            StateHasChanged();
        }

        private void HandleCancel()
        {
            _errors.Clear();
            OnCancelEdit.InvokeAsync();
        }

        private void HandleSubmit()
        {
            if (!Validate()) return;

            if (IsEditMode && EditingResponse != null)
            {
                // Update existing response
                EditingResponse.Values = new Dictionary<string, string>(_values);
                EditingResponse.UpdatedAt = DateTime.UtcNow;
                OnUpdate.InvokeAsync(EditingResponse);
            }
            else
            {
                // New submission
                var response = new FormResponse
                {
                    FormId = Schema.Id,
                    FormTitle = Schema.Title,
                    SubmittedAt = DateTime.UtcNow,
                    Values = new Dictionary<string, string>(_values)
                };
                OnSubmit.InvokeAsync(response);
            }

            _submitted = true;
            StateHasChanged();
        }

        private void ResetForm()
        {
            _values.Clear();
            _errors.Clear();
            _submitted = false;

            // Re-seed defaults for edit mode
            if (IsEditMode && EditingResponse != null)
                _values = new Dictionary<string, string>(EditingResponse.Values);
            else
                foreach (var field in Schema.Fields)
                    if (!string.IsNullOrEmpty(field.DefaultValue))
                        _values[field.Id] = field.DefaultValue;

            StateHasChanged();
        }

        private bool Validate()
        {
            _errors.Clear();

            foreach (var field in Schema.Fields.Where(f => !f.Hidden && !f.ReadOnly))
            {
                var val = GetValue(field.Id);
                var v = field.Validation;

                if (v.Required && string.IsNullOrWhiteSpace(val))
                {
                    _errors[field.Id] = !string.IsNullOrWhiteSpace(v.CustomErrorMessage)
                        ? v.CustomErrorMessage! : $"{field.Label} is required.";
                    continue;
                }
                if (string.IsNullOrEmpty(val)) continue;

                if (v.MinLength.HasValue && val.Length < v.MinLength.Value)
                { _errors[field.Id] = $"Minimum {v.MinLength} characters required."; continue; }

                if (v.MaxLength.HasValue && val.Length > v.MaxLength.Value)
                { _errors[field.Id] = $"Maximum {v.MaxLength} characters allowed."; continue; }

                if (!string.IsNullOrEmpty(v.Pattern))
                {
                    try
                    {
                        if (!System.Text.RegularExpressions.Regex.IsMatch(val, v.Pattern))
                            _errors[field.Id] = !string.IsNullOrWhiteSpace(v.PatternMessage)
                                ? v.PatternMessage! : "Invalid format.";
                    }
                    catch { }
                }

                if (field.Type == FieldType.Number && double.TryParse(val, out var num))
                {
                    if (v.Min.HasValue && num < v.Min.Value)
                    { _errors[field.Id] = $"Minimum value is {v.Min}."; continue; }
                    if (v.Max.HasValue && num > v.Max.Value)
                    { _errors[field.Id] = $"Maximum value is {v.Max}."; continue; }
                }
            }

            StateHasChanged();
            return _errors.Count == 0;
        }
    }
}
