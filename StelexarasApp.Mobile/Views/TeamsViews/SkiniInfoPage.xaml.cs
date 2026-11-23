using AutoMapper;

namespace StelexarasApp.Mobile.Views.TeamsViews;

public partial class SkiniInfoPage : ContentPage
{
    private readonly SkiniViewModel _skiniViewModel;
    private readonly IChildrenService _childrenService;

    public SkiniInfoPage(SkiniResponse skini, IChildrenService childrenService, IMapper mapper)
    {
        InitializeComponent();

        _skiniViewModel = new SkiniViewModel(skini, childrenService, mapper);
        BindingContext = _skiniViewModel;
        _childrenService = childrenService;
    }

    private async void ChildButton_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;

        if (button?.CommandParameter is ChildResponse child)
        {
            var childPage = new ChildInfoPage(_childrenService, child);
            await Navigation.PushModalAsync(childPage);
        }
    }

    private async void OnAddChildClicked(object sender, EventArgs e)
    {
        var fullName = await GetValidFullName();
        if (fullName == null)
            return;

        var age = await GetValidAge();
        var HouseName = await GetValidHouseName();

        var childDto = new CreateChildRequest
        {
            FirstName = fullName,
            LastName = fullName,
            Sex =Sex.Female,
            Age = age,
            HouseName = HouseName,
            IsOnLeave = false,
            ChildType = ChildType.Kataskinotis
        };

        if (await _skiniViewModel.AddChildAsync(childDto))
            await DisplayAlert("ΠΡΟΣΘΗΚΗ", "Δημιουργηθηκε επιτυχώς νέο παιδί!", "OK");
    }

    private async Task<string> GetValidFullName()
    {
        while (true)
        {
            string childSirName = await DisplayPromptAsync("Νέο παιδί", "Γράψτε επιθετο:", "OK", "Άκυρο", "επιθετο", maxLength: 50, keyboard: Keyboard.Text);
            string childFirstName = await DisplayPromptAsync("Νέο παιδί", "Γράψτε όνομα:", "OK", "Άκυρο", "Ονομα", maxLength: 50, keyboard: Keyboard.Text);

            if (string.IsNullOrEmpty(childSirName) || string.IsNullOrEmpty(childFirstName))
                return null;
            var childFullName = childFirstName + " " + childSirName;

            var parts = childFullName.Trim().Split(' ');
            if (parts.Length >= 2)
                return childFullName;
            else
                await DisplayAlert("Σφάλμα!", "Λάθος Στοιχεία ονοματεπωνυμου παιδιου!", "OK");
        }
    }

    private async Task<int> GetValidAge()
    {
        while (true)
        {
            string childAge = await DisplayPromptAsync("Νέο παιδί", "Γράψτε ηλικία παιδιού:", "OK", "Άκυρο", maxLength: 2, keyboard: Keyboard.Numeric);
            if (int.TryParse(childAge, out int age) && age >= 6 && age <= 15)
                return age;
            else
                await DisplayAlert("Σφάλμα!", "Λάθος Στοιχεία ηλικίας παιδιου!", "OK");
        }
    }

    private async Task<string> GetValidHouseName()
    {
        while (true)
        {
            string childHouseName = await DisplayPromptAsync("Νέο παιδί", "Γράψτε όνομα σκηνής:", "OK", "Άκυρο", "Σκηνή", maxLength: 50, keyboard: Keyboard.Text);

            if (string.IsNullOrEmpty(childHouseName))
                await DisplayAlert("Σφάλμα!", "Λάθος Στοιχεία σκηνής παιδιου!", "OK");
            else
                return childHouseName;
        }
    }
}