using Microsoft.AspNetCore.Components;
using Rush.Formbuilder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Components
{
    public partial class FieldItem
    {
        [Parameter, EditorRequired] public FormField Field { get; set; } = default!;
        [Parameter] public bool IsSelected { get; set; }

        private string GetInputType() => Field.Type switch
        {
            FieldType.Email => "email",
            FieldType.Password => "password",
            FieldType.Number => "number",
            FieldType.Tel => "tel",
            FieldType.Url => "url",
            FieldType.Date => "date",
            FieldType.DateTime => "datetime-local",
            FieldType.Time => "time",
            FieldType.Color => "color",
            _ => "text"
        };
    }
}
