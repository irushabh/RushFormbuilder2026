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
        [Inject] public DragDropService? DD { get; set; }


        // ── Lifecycle ────────────────────────────────────────────
        protected override void OnInitialized()
        {
            Builder.OnChange += StateHasChanged;
            DD.OnChange += StateHasChanged;
        }

        // ── Row builder ──────────────────────────────────────────
        private List<List<(FormField field, int globalIndex)>> FieldRows
        {
            get
            {
                var rows = new List<List<(FormField, int)>>();
                var current = new List<(FormField, int)>();
                int cols = 0;
                int maxCols = Builder.Schema.Layout == FormLayout.TwoColumn ? 2 : 1;

                for (int i = 0; i < Builder.Schema.Fields.Count; i++)
                {
                    var f = Builder.Schema.Fields[i];
                    int span = Builder.Schema.Layout == FormLayout.OneColumn
                               ? 1 : Math.Min(f.ColumnSpan, maxCols);

                    if (current.Count > 0 && cols + span > maxCols)
                    {
                        rows.Add(current);
                        current = new();
                        cols = 0;
                    }

                    current.Add((f, i));
                    cols += span;

                    if (cols >= maxCols)
                    {
                        rows.Add(current);
                        current = new();
                        cols = 0;
                    }
                }

                if (current.Count > 0) rows.Add(current);
                return rows;
            }
        }

        // ── Drag events — canvas background ──────────────────────
        private void OnCanvasDragOver()
        {
            // When hovering the canvas background (not a field or gap),
            // treat as drop-at-end
            DD.SetDropTarget(Builder.Schema.Fields.Count);
        }

        private void OnCanvasDragLeave() => DD.ClearDropTarget();

        private void OnCanvasDrop()
        {
            CommitDrop(Builder.Schema.Fields.Count);
        }

        // ── Drag events — field cards ─────────────────────────────
        private void OnFieldDragStart(string fieldId, int index)
        {
            DD.StartCanvasDrag(fieldId, index);
        }

        private void OnFieldDragEnd()
        {
            DD.EndDrag();
        }

        private void OnFieldDragOver(int fieldIndex)
        {
            // Hovering a field card: set drop target to insert BEFORE this field
            DD.SetDropTarget(fieldIndex, onField: true);
        }

        private void OnFieldDrop(int fieldIndex)
        {
            CommitDrop(fieldIndex);
        }

        // ── Commit the drop ───────────────────────────────────────
        private void CommitDrop(int insertBeforeIndex)
        {
            if (DD.IsDraggingFromPalette && DD.DraggingPaletteType.HasValue)
            {
                Builder.AddField(DD.DraggingPaletteType.Value, insertBeforeIndex);
            }
            else if (DD.IsDraggingCanvas && DD.DraggingFieldId != null)
            {
                Builder.MoveField(DD.DraggingFieldId, insertBeforeIndex);
            }
            DD.EndDrag();
        }

        // ── Width toggle ──────────────────────────────────────────
        private void ToggleWidth(FormField field)
        {
            var clone = CloneField(field);
            clone.ColumnSpan = clone.ColumnSpan >= 2 ? 1 : 2;
            Builder.UpdateField(clone);
        }

        private static FormField CloneField(FormField f)
        {
            var opts = new System.Text.Json.JsonSerializerOptions
            { PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase };
            return System.Text.Json.JsonSerializer.Deserialize<FormField>(
                System.Text.Json.JsonSerializer.Serialize(f, opts), opts)!;
        }

        // ── Delete ────────────────────────────────────────────────
        private void HandleDelete(string fieldId)
        {
            if (SelectedFieldId == fieldId) OnFieldSelect.InvokeAsync(null);
            Builder.RemoveField(fieldId);
        }

        private string LayoutBtn(FormLayout l) =>
            $"fb-btn-group-item {(Builder.Schema.Layout == l ? "fb-btn-group-active" : "")}";

        public void Dispose()
        {
            Builder.OnChange -= StateHasChanged;
            DD.OnChange -= StateHasChanged;
        }
    }
}
