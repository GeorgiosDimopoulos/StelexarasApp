using AutoMapper;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StelexarasApp.Mobile.ViewModels.TeamsViewModels;

public class SkiniViewModel : INotifyPropertyChanged
{
    private readonly IChildrenService _childrenService;
    
    public Skini Skini { get; set; }

    public SkiniViewModel(SkiniResponse skini, IChildrenService childrenService, IMapper mapper)
    {
        this.Skini = mapper.Map<Skini>(skini);
        _childrenService = childrenService;
    }

    public async Task<bool> AddChildAsync(CreateChildRequest childDto)
    {
        if (string.IsNullOrEmpty(childDto.FirstName) || string.IsNullOrEmpty(childDto.LastName) || string.IsNullOrEmpty(childDto.HouseName))
            return false;

        var result = await _childrenService.CreateChildInService(childDto);
        if (result.IsSuccess)
        {
            OnPropertyChanged(nameof(Skini.Children));
            return true;
        }
        return false;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
