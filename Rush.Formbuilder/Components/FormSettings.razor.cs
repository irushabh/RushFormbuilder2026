using Microsoft.AspNetCore.Components;
using Rush.Formbuilder.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Components
{
    public partial class FormSettings
    {
        [Inject] public FormBuilderService? Builder { get; set; }
        protected override void OnInitialized() => Builder.OnChange += StateHasChanged;
        public void Dispose() => Builder.OnChange -= StateHasChanged;

        private void OnSubmitTextChange(ChangeEventArgs e)
        {
            var val = e.Value?.ToString();
            Builder.SetSubmitText(string.IsNullOrWhiteSpace(val) ? "Submit" : val);
        }
    }
}
