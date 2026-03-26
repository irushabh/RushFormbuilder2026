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
    public partial class FormCanvas
    {
        [Parameter] public EventCallback<string?> OnFieldSelect { get; set; }
        [Parameter] public string? SelectedFieldId { get; set; }
        [Inject] public FormBuilderService? Builder { get; set; }
        [Inject] public DragDropService? DragDrop { get; set; }

        protected override void OnInitialized()
        {
            Builder.OnChange += StateHasChanged;
            DragDrop.OnChange += StateHasChanged;
        }

        private void OnGridDragOver() { }
        private void OnGridDragLeave() => DragDrop.ClearDropTarget();

        private void OnGridDrop()
        {
            var target = DragDrop.DropTargetIndex ?? Builder.Schema.Fields.Count;
            HandleDropAt(target);
        }

        private void HandleDropAt(int index)
        {
            if (DragDrop.IsDraggingFromPalette && DragDrop.DraggingPaletteType.HasValue)
                Builder.AddField(DragDrop.DraggingPaletteType.Value, index);
            else if (DragDrop.IsDraggingCanvas && DragDrop.DraggingFieldId != null)
                Builder.MoveField(DragDrop.DraggingFieldId, index);
            DragDrop.EndDrag();
        }

        private void HandleDelete(string fieldId)
        {
            if (SelectedFieldId == fieldId) OnFieldSelect.InvokeAsync(null);
            Builder.RemoveField(fieldId);
        }

        private string LayoutBtnClass(FormLayout layout) =>
            $"fb-btn-group-item {(Builder.Schema.Layout == layout ? "fb-btn-group-active" : "")}";

        private string DropIndicatorClass(int index) =>
            DragDrop.DropTargetIndex == index && DragDrop.IsAnyDragging
                ? "fb-drop-indicator fb-drop-indicator-active"
                : "fb-drop-indicator";

        // Computed property so Razor markup never needs a local var declaration
        private List<List<(FormField field, int globalIndex)>> FieldRows =>
            BuildRows(Builder.Schema.Fields, Builder.Schema.Layout);

        // Groups flat field list into visual rows respecting column spans
        private static List<List<(FormField field, int globalIndex)>> BuildRows(
            List<FormField> fields, FormLayout layout)
        {
            var rows = new List<List<(FormField, int)>>();
            var current = new List<(FormField, int)>();
            int cols = 0;
            int maxCols = layout == FormLayout.TwoColumn ? 2 : 1;

            for (int i = 0; i < fields.Count; i++)
            {
                var f = fields[i];
                int span = (layout == FormLayout.OneColumn) ? maxCols
                           : Math.Min(f.ColumnSpan, maxCols);

                // Start a new row if this field won't fit
                if (current.Count > 0 && cols + span > maxCols)
                {
                    rows.Add(current);
                    current = new List<(FormField, int)>();
                    cols = 0;
                }

                current.Add((f, i));
                cols += span;

                // Full-width fields always end their row
                if (cols >= maxCols)
                {
                    rows.Add(current);
                    current = new List<(FormField, int)>();
                    cols = 0;
                }
            }

            if (current.Count > 0) rows.Add(current);
            return rows;
        }

        public void Dispose()
        {
            Builder.OnChange -= StateHasChanged;
            DragDrop.OnChange -= StateHasChanged;
        }
    }
}
