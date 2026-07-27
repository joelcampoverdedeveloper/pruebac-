using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TestC.Application.Interfaces;
using TestC.Application.Services;

namespace TestC
{
    /// <summary>
    /// Clase de configuración de inicio de la aplicación ASP.NET Core.
    /// </summary>
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        /// <summary>
        /// Configura los servicios para la aplicación.
        /// Este método se llama en tiempo de ejecución.
        /// </summary>
        /// <param name="services">Colección de servicios.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            // Configurar inyección de dependencia para el servicio de suma
            // Se usa AddScoped para asegurar que una instancia se crea por cada solicitud HTTP.
            services.AddScoped<ISumApplicationService, SumApplicationService>();
        }

        /// <summary>
        /// Configura el pipeline de solicitudes HTTP.
        /// Este método se llama en tiempo de ejecución.
        /// </summary>
        /// <param name="app">Constructor de aplicaciones.</param>
        /// <param name="env">Entorno de alojamiento web.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}