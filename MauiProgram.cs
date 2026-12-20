using Microsoft.Extensions.Logging;
using TamasDariaLab7.Data;

namespace TamasDariaLab7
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

            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri(Constants.BaseAdress)
            });
            builder.Services.AddSingleton<IShopListService, RestShopListService>();
            builder.Services.AddSingleton<ListEntryPage>(); //ca sa creeze singur clasa o data, la fel ca adddbcontext la asp.net
            builder.Services.AddSingleton<ListPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
