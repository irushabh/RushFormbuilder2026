using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rush.Formbuilder.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDynamicFormBuilder(
            this IServiceCollection services)
        {
            services.AddScoped<FormBuilderService>();
            services.AddScoped<DragDropService>();

            services.AddScoped<LocalStorageService>();

            return services;
        }
    }
}
