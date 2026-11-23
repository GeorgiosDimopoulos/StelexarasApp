using StelexarasApp.Mobile.Factories;

namespace StelexarasApp.Mobile.Views.TeamsViews;

public partial class GeneralTeamsPage : ContentPage
{
    private readonly TomeasViewModel _tomeas2ViewModel;
    private readonly TomeasViewModel _tomeas1ViewModel;
    private readonly KoinotitaViewModel _koinotitaViewModel;
    private readonly SxoliViewModel _sxoliViewModel;
    private readonly IChildrenService _childrenService;
    private readonly ITeamsService _teamsService;
    private readonly IPageFactory pageFactory;

    public GeneralTeamsPage(IChildrenService childrenService, ITeamsService teamsService, IPageFactory pageFactory)
    {
        InitializeComponent();
        _childrenService = childrenService ?? throw new ArgumentNullException(nameof(childrenService));
        _teamsService = teamsService ?? throw new ArgumentNullException(nameof(teamsService));

        _tomeas1ViewModel = new TomeasViewModel(1, _teamsService, _childrenService);
        _tomeas2ViewModel = new TomeasViewModel(2, _teamsService, _childrenService);
        _koinotitaViewModel = new KoinotitaViewModel(_childrenService, _teamsService);
        _sxoliViewModel = new SxoliViewModel(_teamsService, _childrenService);
        this.pageFactory = pageFactory ?? throw new ArgumentNullException(nameof(pageFactory));
    }

    private async Task<TomeasDtoBase> GetTomea(int num)
    {
        var result = await _teamsService.GetTomeaByNameInService(new(), num.ToString());
        return result.Value;
    }

    private async void TomeasA_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TomeasInfoPage(_tomeas1ViewModel, _koinotitaViewModel, _teamsService, _childrenService, pageFactory));
    }

    private async void TomeasB_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TomeasInfoPage(_tomeas2ViewModel, _koinotitaViewModel, _teamsService, _childrenService, pageFactory));
    }

    private async void Sxoli_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SxoliInfoPage(_childrenService, _sxoliViewModel));
    }
}