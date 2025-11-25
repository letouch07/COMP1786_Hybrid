using Microsoft.Extensions.Logging;
using COMP1786_Hybrid.Data; 
using COMP1786_Hybrid.Views; 
using System;
using System.IO;

namespace COMP1786_Hybrid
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

            // THAY BẰNG DÒNG NÀY
            builder.Services.AddSingleton<HikeRepository>();

            return builder.Build();
        }
    }
}
