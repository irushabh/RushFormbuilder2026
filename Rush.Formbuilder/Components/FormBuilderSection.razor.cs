using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Rush.Formbuilder.Models;
using Rush.Formbuilder.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Rush.Formbuilder.Components
{
    public partial class FormBuilderSection
    {
        [Parameter] public string? InitialSchema { get; set; }
        [Parameter] public EventCallback<string> OnSchemaChanged { get; set; }
        [Parameter] public EventCallback<string> OnFormSubmitResponse { get; set; }
        [Inject] public FormBuilderService? Builder { get; set; }
        [Inject] public DragDropService? DragDrop { get; set; }
        [Inject] public IJSRuntime? JS { get; set; }


        private BuilderTab ActiveTab = BuilderTab.Build;
        private string? SelectedFieldId;
        private List<FormResponse> _responses = new();
        private string _toastMessage = string.Empty;
        private bool _toastVisible;
        private System.Timers.Timer? _toastTimer;

        private FormField? SelectedField =>
            Builder.Schema.Fields.FirstOrDefault(f => f.Id == SelectedFieldId);

        protected override void OnInitialized()
        {
            if (!string.IsNullOrWhiteSpace(InitialSchema))
                Builder.LoadFromJson(InitialSchema);
            Builder.OnChange += HandleBuilderChange;
            DragDrop.OnChange += StateHasChanged;
        }

        protected override void OnParametersSet()
        {
            if (!string.IsNullOrWhiteSpace(InitialSchema))
                Builder.LoadFromJson(InitialSchema);
        }

        private void SetTab(BuilderTab tab)
        {
            ActiveTab = tab;
            StateHasChanged();
        }

        private void HandleBuilderChange()
        {
            InvokeAsync(async () =>
            {
                StateHasChanged();
                //if (OnSchemaChanged.HasDelegate)
                //    await OnSchemaChanged.InvokeAsync(Builder.ToJson());
            });
        }

        private void SelectField(string? fieldId)
        {
            SelectedFieldId = fieldId;
            StateHasChanged();
        }

        private void HandleFieldUpdate(FormField u) => Builder.UpdateField(u);
        private void HandleFieldDuplicate(string id) => Builder.DuplicateField(id);
        private void HandleFieldDelete(string id)
        {
            if (SelectedFieldId == id) SelectedFieldId = null;
            Builder.RemoveField(id);
        }

        private async Task HandleFormSubmit(FormResponse response)
        {
            _responses.Insert(0, response);
            StateHasChanged();
            ShowToast($"Response #{_responses.Count} recorded!");

            if (OnFormSubmitResponse.HasDelegate)
                await OnFormSubmitResponse.InvokeAsync(Builder.ToResponseJson(response));
        }

        private void HandleResponsesChanged(List<FormResponse> updated)
        {
            _responses = updated;
            StateHasChanged();
        }

        private async Task HandleReset()
        {
            SelectedFieldId = null;
            Builder.Reset();
            ShowToast("Form reset");
            if (OnSchemaChanged.HasDelegate)
                await OnSchemaChanged.InvokeAsync(Builder.ToJson());
        }

        private async Task HandleExport()
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", Builder.ToJson());
            ShowToast("JSON copied!");
            if (OnSchemaChanged.HasDelegate)
                await OnSchemaChanged.InvokeAsync(Builder.ToJson());
        }

        private async Task CopyJson()
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", Builder.ToJson());
            ShowToast("Copied!");
        }

        private async Task ImportJson(InputFileChangeEventArgs e)
        {
            using var stream = e.File.OpenReadStream(maxAllowedSize: 1_048_576);
            using var reader = new System.IO.StreamReader(stream);
            var json = await reader.ReadToEndAsync();
            Builder.LoadFromJson(json);
            ShowToast("Schema imported!");
        }

        private void OnTitleChange(ChangeEventArgs e) =>
            Builder.SetTitle(e.Value?.ToString() ?? string.Empty);

        private void ShowToast(string msg)
        {
            _toastMessage = msg;
            _toastVisible = true;
            StateHasChanged();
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

        private string TabClass(BuilderTab tab) =>
            ActiveTab == tab ? "fb-tab-btn fb-tab-active" : "fb-tab-btn";

        public void Dispose()
        {
            Builder.OnChange -= HandleBuilderChange;
            DragDrop.OnChange -= StateHasChanged;
            _toastTimer?.Dispose();
        }

        private enum BuilderTab { Build, Preview, Responses, Json }
    }
}
