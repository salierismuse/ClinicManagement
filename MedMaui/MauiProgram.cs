using Microsoft.Extensions.Logging;
using Library.Medical.Services;
using MedMaui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MedMaui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
			builder.Logging.AddDebug();
#endif

            // Register API client for patients. Update port if your API runs on a different port.
            builder.Services.AddHttpClient<IPatientApi, PatientApiService>(client =>
            {
                client.BaseAddress = new Uri("http://localhost:5272/");
            });

            // Register MainViewModel for DI
            builder.Services.AddSingleton<MainViewModel>();

            return builder.Build();
        }
    }
}
