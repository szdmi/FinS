using Microsoft.Extensions.Logging;
using SQLite;
using Microcharts.Maui;
using FinS.Data;
using CommunityToolkit.Maui;
using FinS.ViewModels;
using FinS.Pages;


namespace FinS
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            //SQLiteConnection sqlite_conn;
            
            

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMicrocharts()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<DB>()
                .AddSingleton<HomeViewModel>()
                .AddSingleton<MainPage>();
            return builder.Build();
        }
    }
}
