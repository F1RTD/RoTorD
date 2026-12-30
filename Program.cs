using Microsoft.AspNetCore.DataProtection;
using RoTorD.Components;
using RoTorD.Data;
using RoTorD.Hubs;
using RoTorD.Interfaces;
using RoTorD.Services;

namespace RoTorD
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AppConfig.Load();

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();
            builder.Services.AddSignalR();
            builder.Services.AddSingleton<IAzimutService, AzimutService>();
            builder.Services.AddSingleton<ISerialService, SerialService>();
            builder.Services.AddHostedService(sp => (AzimutService)sp.GetRequiredService<IAzimutService>());
            builder.Services.AddHostedService(provider => (SerialService)provider.GetRequiredService<ISerialService>());          
            builder.Services.AddSingleton<DataService>();

            // Persist DataProtection keys dans un dossier local
            var keyPath = Path.Combine(AppContext.BaseDirectory, "DataProtectionKeys");
            builder.Services.AddDataProtection()
                   .PersistKeysToFileSystem(new DirectoryInfo(keyPath))
                   .SetApplicationName("RoTorD");


            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenAnyIP(5000); // HTTP

            });
            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseAntiforgery();
            app.UseStaticFiles();
            app.MapStaticAssets();
            app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
            app.MapHub<DataHub>("/datahub");    
            app.Run();
        }
    }
}
