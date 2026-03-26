using Rush.Formbuilder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Services
{
    public class DragDropService
    {
        // Dragging a palette item (new field)
        public FieldType? DraggingPaletteType { get; private set; }

        // Dragging an existing field on canvas
        public string? DraggingFieldId { get; private set; }
        public int DragStartIndex { get; private set; }

        // Drop target
        public int? DropTargetIndex { get; private set; }

        public bool IsDraggingFromPalette => DraggingPaletteType.HasValue;
        public bool IsDraggingCanvas => DraggingFieldId != null;
        public bool IsAnyDragging => IsDraggingFromPalette || IsDraggingCanvas;

        public event Action? OnChange;

        public void StartPaletteDrag(FieldType type)
        {
            DraggingPaletteType = type;
            DraggingFieldId = null;
            Notify();
        }

        public void StartCanvasDrag(string fieldId, int index)
        {
            DraggingFieldId = fieldId;
            DragStartIndex = index;
            DraggingPaletteType = null;
            Notify();
        }

        public void SetDropTarget(int index)
        {
            if (DropTargetIndex != index)
            {
                DropTargetIndex = index;
                Notify();
            }
        }

        public void ClearDropTarget()
        {
            DropTargetIndex = null;
            Notify();
        }

        public void EndDrag()
        {
            DraggingPaletteType = null;
            DraggingFieldId = null;
            DropTargetIndex = null;
            Notify();
        }

        private void Notify() => OnChange?.Invoke();
    }
}
