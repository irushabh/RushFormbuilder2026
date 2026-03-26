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
    public partial class ThemeSelector
    {
        [Inject] public FormBuilderService? Builder { get; set; }
        private FormTheme _theme = new();

        private static readonly List<FormTheme> Presets = new()
    {
        new() { Name="Default",  PrimaryColor="#4F46E5", BackgroundColor="#FFFFFF", SurfaceColor="#F9FAFB", TextColor="#111827", BorderColor="#D1D5DB", LabelColor="#374151", BorderRadius="6px",  FontSize="14px", FontFamily="Inter, system-ui, sans-serif" },
        new() { Name="Ocean",    PrimaryColor="#0EA5E9", BackgroundColor="#F0F9FF", SurfaceColor="#E0F2FE", TextColor="#0C4A6E", BorderColor="#BAE6FD", LabelColor="#075985", BorderRadius="8px",  FontSize="14px", FontFamily="Inter, system-ui, sans-serif" },
        new() { Name="Forest",   PrimaryColor="#16A34A", BackgroundColor="#F0FDF4", SurfaceColor="#DCFCE7", TextColor="#14532D", BorderColor="#BBF7D0", LabelColor="#166534", BorderRadius="6px",  FontSize="14px", FontFamily="Inter, system-ui, sans-serif" },
        new() { Name="Sunset",   PrimaryColor="#EA580C", BackgroundColor="#FFF7ED", SurfaceColor="#FFEDD5", TextColor="#431407", BorderColor="#FED7AA", LabelColor="#9A3412", BorderRadius="4px",  FontSize="14px", FontFamily="Inter, system-ui, sans-serif" },
        new() { Name="Midnight", PrimaryColor="#818CF8", BackgroundColor="#1E1B4B", SurfaceColor="#312E81", TextColor="#E0E7FF", BorderColor="#4338CA", LabelColor="#C7D2FE", BorderRadius="8px",  FontSize="14px", FontFamily="Inter, system-ui, sans-serif" },
        new() { Name="Rose",     PrimaryColor="#E11D48", BackgroundColor="#FFF1F2", SurfaceColor="#FFE4E6", TextColor="#881337", BorderColor="#FECDD3", LabelColor="#9F1239", BorderRadius="12px", FontSize="14px", FontFamily="Inter, system-ui, sans-serif" },
        new() { Name="Slate",    PrimaryColor="#475569", BackgroundColor="#F8FAFC", SurfaceColor="#F1F5F9", TextColor="#0F172A", BorderColor="#CBD5E1", LabelColor="#334155", BorderRadius="4px",  FontSize="14px", FontFamily="Inter, system-ui, sans-serif" },
        new() { Name="Teal",     PrimaryColor="#0D9488", BackgroundColor="#F0FDFA", SurfaceColor="#CCFBF1", TextColor="#134E4A", BorderColor="#99F6E4", LabelColor="#0F766E", BorderRadius="6px",  FontSize="14px", FontFamily="Inter, system-ui, sans-serif" },
    };

        protected override void OnInitialized()
        {
            SyncFromBuilder();
            Builder.OnChange += OnBuilderChange;
        }

        // Mutates a copy, pushes to service, then re-syncs display
        private void Update(Action<FormTheme> mutate)
        {
            var copy = CloneTheme(_theme);
            mutate(copy);
            Builder.SetTheme(copy);
            _theme = Builder.Schema.Theme;
            StateHasChanged();
        }

        private void ApplyPreset(FormTheme preset)
        {
            Builder.SetTheme(CloneTheme(preset));
            _theme = Builder.Schema.Theme;
            StateHasChanged();
        }

        private bool IsActive(FormTheme p) =>
            p.PrimaryColor == _theme.PrimaryColor &&
            p.BackgroundColor == _theme.BackgroundColor;

        private void SyncFromBuilder() => _theme = CloneTheme(Builder.Schema.Theme);

        private void OnBuilderChange()
        {
            SyncFromBuilder();
            InvokeAsync(StateHasChanged);
        }

        private static FormTheme CloneTheme(FormTheme t) => new()
        {
            Name = t.Name,
            PrimaryColor = t.PrimaryColor,
            BackgroundColor = t.BackgroundColor,
            SurfaceColor = t.SurfaceColor,
            TextColor = t.TextColor,
            BorderColor = t.BorderColor,
            LabelColor = t.LabelColor,
            ErrorColor = t.ErrorColor,
            SuccessColor = t.SuccessColor,
            BorderRadius = t.BorderRadius,
            FontSize = t.FontSize,
            InputPadding = t.InputPadding,
            FontFamily = t.FontFamily
        };

        public void Dispose() => Builder.OnChange -= OnBuilderChange;
    }
}
