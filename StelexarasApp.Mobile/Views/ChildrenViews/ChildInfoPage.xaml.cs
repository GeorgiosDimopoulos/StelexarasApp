namespace StelexarasApp.Mobile.Views.ChildrenViews
{
    public partial class ChildInfoPage : ContentPage
    {
        private ChildInfoViewModel? _childviewModel;
        private bool isSkiniPickerFilled = false;
        private bool isChildLeaveFieldFilled = false;
        private ChildResponse _childDto;
        private SkiniDtoBase _skini;
        private bool isChildNameFilled = false;
        private bool isChildAgeFilled = false;

        public ChildInfoPage(IChildrenService peopleService, ChildResponse child)
        {
            InitializeComponent();
            _childDto = child;
            _childviewModel = new ChildInfoViewModel(_childDto, peopleService, _childDto.HouseName ?? string.Empty);
            _skini = new SkiniDtoBase();
            BindingContext = _childviewModel;
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_childviewModel is null)
            {
                return;
            }

            await _childviewModel.DeleteChildAsync(_childDto.Id);
            await Navigation.PopAsync();
        }

        private void OnChildNameEntryFocused(object sender, FocusEventArgs e)
        {
            SkiniPicker.IsVisible = true;
            SkiniPicker.Focus();
        }

        private void OnChildNameEntryUnfocused(object sender, FocusEventArgs e)
        {
            if (string.IsNullOrEmpty(ChildName.Text))
            {
                isChildNameFilled = false;
                SkiniPicker.IsEnabled = false;
                SaveButton.IsEnabled = false;
            }
            else
            {
                _childDto.Age = int.Parse(ChildAge.Text);
                isChildNameFilled = true;
            }
        }

        private void OnSkiniEntryFocused(object sender, FocusEventArgs e)
        {
            isChildNameFilled = true;
            SkiniPicker.IsEnabled = true;
            SaveButton.IsEnabled = true;
        }

        private void OnAdeiaEntryFocused(object sender, FocusEventArgs e)
        {
            isChildLeaveFieldFilled = true;
            SaveButton.IsEnabled = true;
        }

        private void OnAgeEntryFocused(object sender, FocusEventArgs e)
        {
            isChildAgeFilled = true;
            var age = int.Parse(ChildAge.Text);
            SaveButton.IsEnabled = true;
        }

        private async void OnSkiniPickerUnfocused(object sender, FocusEventArgs e)
        {
            SkiniPicker.IsVisible = false;

            try
            {
                _skini = (SkiniDtoBase)SkiniPicker.SelectedItem;
                SaveButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Σφάλμα", ex.Message, "OK");
            }
        }

        // ToDo: should be removed!
        //private async void OnSaveClicked(object sender, EventArgs e)
        //{
        //    if (isChildNameFilled || isChildLeaveFieldFilled || isChildAgeFilled && _skini is not null)
        //    {
        //        _childDto.FullName = ChildName.Text;
        //        _childDto.Age = int.Parse(ChildAge.Text);
        //        _childDto.HouseName = _skini.Name;

        //        if (await _childviewModel.UpdateChildAsync(_childDto, _skini))
        //        {
        //            SaveButton.IsEnabled = false;
        //        }
        //        else
        //        {
        //            await DisplayAlert("Σφάλμα", "Παρακαλώ συμπληρώστε όλα τα πεδία", "OK");
        //        }
        //    }
        //    else
        //    {
        //        await DisplayAlert("Σφάλμα", "Παρακαλώ συμπληρώστε όλα τα πεδία", "OK");
        //    }
        //}
    }
}