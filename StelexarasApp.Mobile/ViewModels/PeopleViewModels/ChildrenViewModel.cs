using System.Collections.ObjectModel;
using System.ComponentModel;

namespace StelexarasApp.Mobile.ViewModels.PeopleViewModels;

public class ChildrenViewModel : INotifyPropertyChanged
{
    private readonly IChildrenService _childService;

    public ObservableCollection<ChildDtoBase> ChildrenList { get; set; }

    public ChildrenViewModel(IChildrenService childService)
    {
        _childService = childService;
        ChildrenList = new ObservableCollection<ChildDtoBase>();
        LoadChildren();
    }

    private void LoadChildren()
    {
        // ToDo: Load your data into ChildrenList
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
