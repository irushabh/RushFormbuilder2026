using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Rush.Formbuilder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Components
{
    public partial class FormResponseViewer
    {
        [Inject] public IJSRuntime JS { get; set; }

        [Parameter, EditorRequired] public FormSchema? Schema { get; set; }
        [Parameter, EditorRequired] public List<FormResponse> Responses { get; set; } = new();
        [Parameter] public EventCallback<List<FormResponse>> ResponsesChanged { get; set; }

        private int _selectedIndex = 0;
        private ResponseView _view = ResponseView.Formatted;
        private bool _toastVisible;
        private string _toastMessage = string.Empty;
        private System.Timers.Timer? _toastTimer;

        private FormResponse? _selectedResponse =>
            Responses.Count > 0 ? Responses.ElementAtOrDefault(_selectedIndex) : null;

        private static readonly JsonSerializerOptions _opts = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        protected override void OnParametersSet()
        {
            if (_selectedIndex >= Responses.Count)
                _selectedIndex = Math.Max(0, Responses.Count - 1);
        }

        // ── Navigation ───────────────────────────────────────────
        private void SelectResponse(int idx)
        {
            _selectedIndex = idx;
            _view = ResponseView.Formatted;
            StateHasChanged();
        }

        private void SwitchView(ResponseView v)
        {
            _view = v;
            StateHasChanged();
        }

        // ── Edit callbacks from FormPreview ──────────────────────
        private void HandleUpdate(FormResponse updated)
        {
            // Response is mutated in-place by FormPreview; just notify parent
            ResponsesChanged.InvokeAsync(new List<FormResponse>(Responses));
            _view = ResponseView.Formatted;
            ShowToast("Response updated successfully!");
            StateHasChanged();
        }

        private void HandleCancelEdit()
        {
            _view = ResponseView.Formatted;
            StateHasChanged();
        }

        // ── Delete / Clear ───────────────────────────────────────
        private void DeleteSelected()
        {
            if (Responses.Count == 0) return;
            Responses.RemoveAt(_selectedIndex);
            _selectedIndex = Math.Max(0, Math.Min(_selectedIndex, Responses.Count - 1));
            _view = ResponseView.Formatted;
            ResponsesChanged.InvokeAsync(new List<FormResponse>(Responses));
            StateHasChanged();
        }

        private void ClearAll()
        {
            Responses.Clear();
            _selectedIndex = 0;
            _view = ResponseView.Formatted;
            ResponsesChanged.InvokeAsync(new List<FormResponse>());
            StateHasChanged();
        }

        // ── Copy / Download ──────────────────────────────────────
        private async Task CopySelected()
        {
            if (_selectedResponse == null) return;
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", GetJson(_selectedResponse));
            ShowToast("Response copied!");
        }

        private async Task CopyAll()
        {
            var json = JsonSerializer.Serialize(Responses, _opts);
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", json);
            ShowToast("All responses copied!");
        }

        private async Task DownloadAll()
        {
            var json = JsonSerializer.Serialize(Responses, _opts);
            var filename = $"responses_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            await JS.InvokeVoidAsync("FormBuilder.downloadJson", filename, json);
            ShowToast("Downloaded!");
        }

        // ── Helpers ──────────────────────────────────────────────
        private string GetJson(FormResponse r) => JsonSerializer.Serialize(r, _opts);

        private string GetSummary(FormResponse r)
        {
            var first = r.Values.FirstOrDefault();
            if (first.Key == null) return "Empty response";
            var fieldDef = Schema?.Fields.FirstOrDefault(f => f.Id == first.Key);
            var label = fieldDef?.Label ?? first.Key;
            var val = string.IsNullOrWhiteSpace(first.Value) ? "(empty)" : first.Value;
            return $"{label}: {(val.Length > 28 ? val[..28] + "…" : val)}";
        }

        private RenderFragment RenderFieldValue(FormField? field, string value) => b =>
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                b.OpenElement(0, "span"); b.AddAttribute(1, "class", "frv-value-empty");
                b.AddContent(2, "(empty)"); b.CloseElement(); return;
            }
            if (field?.Type == FieldType.Checkbox)
            {
                b.OpenElement(0, "span");
                b.AddAttribute(1, "class", value == "true" ? "frv-badge-yes" : "frv-badge-no");
                b.AddContent(2, value == "true" ? "✓ Yes" : "✗ No");
                b.CloseElement(); return;
            }
            if (field?.Type == FieldType.Rating)
            {
                var s = int.TryParse(value, out var n) ? n : 0;
                b.OpenElement(0, "span"); b.AddAttribute(1, "class", "frv-value-rating");
                b.AddContent(2, new string('★', s) + new string('☆', 5 - s));
                b.CloseElement(); return;
            }
            if (field?.Type == FieldType.Color)
            {
                b.OpenElement(0, "span"); b.AddAttribute(1, "class", "frv-value-color");
                b.OpenElement(2, "span"); b.AddAttribute(3, "class", "frv-color-dot");
                b.AddAttribute(4, "style", $"background:{value}"); b.CloseElement();
                b.AddContent(5, value); b.CloseElement(); return;
            }
            b.OpenElement(0, "span"); b.AddAttribute(1, "class", "frv-value-text");
            b.AddContent(2, value); b.CloseElement();
        };

        private string ViewTabClass(ResponseView v) =>
            _view == v ? "frv-tab-btn frv-tab-active" : "frv-tab-btn";

        private void ShowToast(string msg)
        {
            _toastMessage = msg; _toastVisible = true; StateHasChanged();
            _toastTimer?.Dispose();
            _toastTimer = new System.Timers.Timer(2500);
            _toastTimer.Elapsed += (_, _) =>
            {
                _toastVisible = false;
                InvokeAsync(StateHasChanged);
                _toastTimer?.Dispose();
            };
            _toastTimer.AutoReset = false;
            _toastTimer.Start();
        }

        public void Dispose() => _toastTimer?.Dispose();

        private enum ResponseView { Formatted, Edit, Raw, Tree }
    }
}
