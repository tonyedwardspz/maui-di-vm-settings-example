using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using MusicGrabber.Interfaces;
using MusicGrabber.Models;
using MusicGrabber.Services;
using MusicGrabber.ViewModels;

namespace MusicGrabber;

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
        
        using var stream = FileSystem.OpenAppPackageFileAsync("appsettings.json")
            .GetAwaiter()
            .GetResult();

        builder.Configuration.AddJsonStream(stream);
        
        builder.Services.Configure<SshOptions>(
            builder.Configuration.GetSection("Ssh"));

#if DEBUG
        builder.Logging.AddDebug();
#endif
        
        builder.Services.AddSingleton<IRsyncService, RsyncService>();
        builder.Services.AddSingleton<IYouTubeService, YouTubeService>();
        
        builder.Services.AddTransient<MainPageViewModel>();
        
        builder.Services.AddTransient<MainPage>();

        return builder.Build();
    }
}