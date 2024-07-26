using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Markup;
using CurrencyConverter.Services;
using CurrencyConverter.Views;
using Microsoft.Extensions.Logging;

namespace CurrencyConverter
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitMarkup()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIconsRegular");
                    fonts.AddFont("MaterialIconsOutlined-Regular.otf", "MaterialIconsOutlined");
                    fonts.AddFont("MaterialIconsRound-Regular.otf", "MaterialIconsRound");
                    fonts.AddFont("MaterialIconsSharp-Regular.otf", "MaterialIconsSharp");
                    fonts.AddFont("MaterialIconsTwoTone-Regular.otf", "MaterialIconsTwoTone");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<CurrencyService>();
            builder.Services.AddSingleton<ConvertViewModel>();
            builder.Services.AddSingleton<ConvertPageCS>();
            builder.Services.AddSingleton<ConvertPage>();

            builder.Services.AddTransient<CurrencyViewModel>();
            builder.Services.AddTransient<CurrencyPage>();

            return builder.Build();
        }
    }
}
