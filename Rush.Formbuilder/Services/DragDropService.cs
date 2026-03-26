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
        // ── Palette drag (new field) ─────────────────────────────
        public FieldType? DraggingPaletteType { get; private set; }

        // ── Canvas drag (existing field) ─────────────────────────
        public string? DraggingFieldId { get; private set; }
        public int DragSourceIndex { get; private set; } = -1;

        // ── Drop target ──────────────────────────────────────────
        public int? DropTargetIndex { get; private set; }  // insert-before index
        public bool IsDroppingOnField { get; private set; }  // hovering a field card vs gap

        // ── State queries ────────────────────────────────────────
        public bool IsDraggingFromPalette => DraggingPaletteType.HasValue;
        public bool IsDraggingCanvas => DraggingFieldId != null;
        public bool IsAnyDragging => IsDraggingFromPalette || IsDraggingCanvas;

        public event Action? OnChange;

        // ── Start ────────────────────────────────────────────────
        public void StartPaletteDrag(FieldType type)
        {
            DraggingPaletteType = type;
            DraggingFieldId = null;
            DropTargetIndex = null;
            Notify();
        }

        public void StartCanvasDrag(string fieldId, int index)
        {
            DraggingFieldId = fieldId;
            DragSourceIndex = index;
            DraggingPaletteType = null;
            DropTargetIndex = null;
            Notify();
        }

        // ── Drop target tracking ─────────────────────────────────
        public void SetDropTarget(int index, bool onField = false)
        {
            if (DropTargetIndex == index && IsDroppingOnField == onField) return;
            DropTargetIndex = index;
            IsDroppingOnField = onField;
            Notify();
        }

        public void ClearDropTarget()
        {
            if (DropTargetIndex == null) return;
            DropTargetIndex = null;
            IsDroppingOnField = false;
            Notify();
        }

        // ── End ──────────────────────────────────────────────────
        public void EndDrag()
        {
            DraggingPaletteType = null;
            DraggingFieldId = null;
            DragSourceIndex = -1;
            DropTargetIndex = null;
            IsDroppingOnField = false;
            Notify();
        }

        // ── Helper: should we show indicator at this gap index? ──
        public bool IsDropIndicatorActive(int gapIndex)
        {
            if (!IsAnyDragging || DropTargetIndex == null) return false;
            if (DropTargetIndex != gapIndex) return false;

            // For canvas drag: don't show indicator at the field's own
            // position or immediately after it (would be a no-op)
            if (IsDraggingCanvas)
            {
                if (gapIndex == DragSourceIndex || gapIndex == DragSourceIndex + 1)
                    return false;
            }
            return true;
        }

        private void Notify() => OnChange?.Invoke();
    }
}
