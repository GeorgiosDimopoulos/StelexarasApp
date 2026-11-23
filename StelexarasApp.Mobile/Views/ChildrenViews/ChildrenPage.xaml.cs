namespace StelexarasApp.Mobile.Views.ChildrenViews
{
    public partial class ChildrenPage : ContentPage
    {
        private readonly IChildrenService _childService;
        private readonly ChildrenViewModel childrenViewModel;

        public ChildrenPage(IChildrenService childService)
        {
            InitializeComponent();
            _childService = childService;
            BindingContext = childrenViewModel = new ChildrenViewModel(_childService);
        }

        private void OnChildSelected(object sender, SelectionChangedEventArgs e)
        {
            var selectedChild = e.CurrentSelection.FirstOrDefault() as ChildDtoBase;
            if (selectedChild != null)
            {
                // ToDo: Handle the selection, e.g., navigate to a detail page
            }
        }

        private void AddChild_Clicked(object sender, EventArgs e)
        {
            // ToDo: Handle the add button click
        }
    }
}