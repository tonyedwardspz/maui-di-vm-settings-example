using MusicGrabber.ViewModels;

namespace MusicGrabber;

public partial class MainPage : ContentPage
{
    

    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    
}