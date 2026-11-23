using StelexarasApp.Mobile.Factories;

namespace StelexarasApp.Mobile.Views.TeamsViews;

public partial class KoinotitaInfoPage : ContentPage
{
    private IChildrenService _childrenService;
    private ITeamsService _teamsService;
    private IPageFactory _pageFactory;

    public KoinotitaResponse Koinotita { get; set; }

    public KoinotitaInfoPage(ITeamsService teamsService,
        IChildrenService childrenService,
        KoinotitaViewModel koinotitaViewModel,
        IPageFactory pageFactory)
    {
        InitializeComponent();
        _teamsService = teamsService;

        _childrenService = childrenService;
        _pageFactory = pageFactory;
        Koinotita = koinotitaViewModel.Koinotita ?? new KoinotitaResponse();
    }

    private async void SkiniButton_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var skini = button?.CommandParameter as SkiniResponse;

        if (skini != null)
        {
            var skiniPage = _pageFactory.Create<SkiniInfoPage>(skini);
            await Navigation.PushModalAsync(skiniPage);
        }
    }
}