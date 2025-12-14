using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using MusicGrabber.Models;

namespace MusicGrabber.ViewModels;

public partial class MainPageViewModel: ObservableObject
{
    int count = 0;
    
    [ObservableProperty]
    private string counterText = "Click Me";
    
    private readonly SshOptions _options;
    
    public MainPageViewModel(IOptions<SshOptions> options)
    {
        _options = options.Value;
        Console.WriteLine(_options.User);
    }
    
    [RelayCommand]
    private void IncrementCounter()
    {
        count++;

        if (count == 1)
            CounterText = $"Clicked {count} time";
        else
            CounterText = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterText);
    }
}