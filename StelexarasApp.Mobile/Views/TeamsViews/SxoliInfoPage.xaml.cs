namespace StelexarasApp.Mobile.Views.TeamsViews;

public partial class SxoliInfoPage : ContentPage
{
    private readonly SxoliViewModel _sxoliViewModel;
    private readonly IChildrenService _childrenService;

    public SxoliInfoPage(IChildrenService childrenService, SxoliViewModel sxoliViewModel)
    {
        InitializeComponent();
        _childrenService = childrenService ?? throw new ArgumentNullException(nameof(childrenService));
        _sxoliViewModel = sxoliViewModel ?? throw new ArgumentNullException(nameof(sxoliViewModel));
        BindingContext = _sxoliViewModel ?? throw new ArgumentNullException(nameof(_sxoliViewModel));
    }

    private async void ChildButton_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var child = button?.CommandParameter as ChildResponse;

        if (child != null)
        {
            var childPage = new ChildInfoPage(_childrenService, child);
            await Navigation.PushModalAsync(childPage);
        }
    }

    private async void AddEkpaideuomenos(object sender, EventArgs e)
    {
        CreateChildRequest child = null;

        while (child == null)
        {
            var fullName = await GetValidFullName();
            if (fullName == null)
                return;

            var age = await GetValidAge();
            var HouseName = await GetValidHouseName();

            child = new CreateChildRequest
            {
                FirstName = fullName.Split(' ')[0],
                LastName = string.Join(' ', fullName.Split(' ')[1..]),
                Age = age,
                HouseName = HouseName,
                IsOnLeave = false,
                ChildType = ChildType.Ekpaideuomenos
            };
        }

        if (await _sxoliViewModel.AddEkpaideuomenos(child))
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
