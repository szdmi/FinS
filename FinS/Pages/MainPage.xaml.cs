using FinS.ViewModels;
using Microcharts;
using SkiaSharp;
using System.Threading.Tasks;

namespace FinS.Pages;


public partial class MainPage : ContentPage
{
    private readonly HomeViewModel homeViewModel;


    
    public MainPage(HomeViewModel homeViewModel)
    {
        InitializeComponent();

        
        this.homeViewModel = homeViewModel;
        BindingContext = this.homeViewModel;
        Initialize();
    }

    public async void Initialize()
    {
        await homeViewModel.InitializeAsync();


    }


}
