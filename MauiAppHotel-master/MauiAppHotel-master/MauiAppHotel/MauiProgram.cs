using Microsoft.Extensions.Logging;
// Você precisa garantir que esta importação exista se for usar UseMauiCompatibility()
using Microsoft.Maui.Controls.Compatibility.Hosting;

namespace MauiAppHotel
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
              .UseMauiApp<App>()
                      .UseMauiCompatibility() // <--- INSIRA AQUI!
                      .ConfigureFonts(fonts =>
                      {
                          fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                          fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                          fonts.AddFont("Kalam-Bold.ttf", "KalamBold");
                          fonts.AddFont("Kalam-Light.ttf", "KalamLight");
                          fonts.AddFont("Kalam-Regular.ttf", "Kalam");
                      });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}