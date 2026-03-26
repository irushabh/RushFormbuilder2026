using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Services
{
    public class LocalStorageService(IJSRuntime js)
    {
        public async Task SetAsync(string key, string value) =>
            await js.InvokeVoidAsync("localStorage.setItem", key, value);

        public async Task<string?> GetAsync(string key) =>
            await js.InvokeAsync<string?>("localStorage.getItem", key);

        public async Task RemoveAsync(string key) =>
            await js.InvokeVoidAsync("localStorage.removeItem", key);
    }
}
