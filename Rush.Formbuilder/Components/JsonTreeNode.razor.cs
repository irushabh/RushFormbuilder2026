using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Components
{
    public partial class JsonTreeNode
    {
        [Parameter] public string Label { get; set; } = string.Empty;
        [Parameter] public string Value { get; set; } = string.Empty;
        [Parameter] public bool IsRoot { get; set; }

        private bool _expanded = true;
        private bool _isObject;
        private bool _isArray;
        private bool _isString;
        private bool _isNumber;
        private bool _isBool;
        private bool _isNull;

        private Dictionary<string, JsonElement>? _objProps;
        private List<JsonElement>? _arrItems;
        private string _displayValue = string.Empty;

        protected override void OnParametersSet() => Parse();

        private void Parse()
        {
            if (string.IsNullOrWhiteSpace(Value)) { _isNull = true; return; }

            try
            {
                var doc = JsonDocument.Parse(Value);
                var el = doc.RootElement;

                _isObject = el.ValueKind == JsonValueKind.Object;
                _isArray = el.ValueKind == JsonValueKind.Array;
                _isString = el.ValueKind == JsonValueKind.String;
                _isNumber = el.ValueKind == JsonValueKind.Number;
                _isBool = el.ValueKind is JsonValueKind.True or JsonValueKind.False;
                _isNull = el.ValueKind == JsonValueKind.Null;

                if (_isObject)
                {
                    _objProps = el.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone());
                }
                else if (_isArray)
                {
                    _arrItems = el.EnumerateArray().Select(e => e.Clone()).ToList();
                }
                else
                {
                    _displayValue = el.ValueKind == JsonValueKind.String
                        ? $"\"{el.GetString()}\""
                        : el.GetRawText();
                }
            }
            catch
            {
                _isString = true;
                _displayValue = Value;
            }
        }

        private void Toggle() => _expanded = !_expanded;

        private string OpenBracket => _isObject ? "{" : "[";
        private string CloseBracket => _isObject ? "}" : "]";

        private string CollapsedHint
        {
            get
            {
                if (_isObject && _objProps != null)
                    return $" {_objProps.Count} propert{(_objProps.Count == 1 ? "y" : "ies")} ";
                if (_isArray && _arrItems != null)
                    return $" {_arrItems.Count} item{(_arrItems.Count == 1 ? "" : "s")} ";
                return " … ";
            }
        }

        private string DisplayValue => _displayValue;

        private string ValueClass
        {
            get
            {
                if (_isString) return "jtn-val-string";
                if (_isNumber) return "jtn-val-number";
                if (_isBool) return "jtn-val-bool";
                if (_isNull) return "jtn-val-null";
                return "jtn-val-string";
            }
        }
    }
}
