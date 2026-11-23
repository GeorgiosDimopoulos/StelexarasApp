using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;

namespace StelexarasApp.Mobile.ViewModels.PeopleViewModels;

public class StaffViewModel : INotifyPropertyChanged
{
    private readonly IStaffService _staffService;
    private readonly IApiService _apiService;

    public ObservableCollection<StaffResponse> AllStaff { get; set; }

    public StaffViewModel(IApiService apiService, IStaffService staffService)
    {
        _staffService = staffService ?? throw new ArgumentNullException(nameof(staffService));
        _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
        AllStaff = new ObservableCollection<StaffResponse>();
        _ = LoadAllStaffAsync();
    }

    public async Task LoadAllStaffAsync()
    {
        try
        {
            AllStaff.Clear();

            var allStaff = await _staffService.GetStelexi(null, new()
            {
                IncludePlace = true
            });

            if (allStaff == null)
                return;

            AllStaff = allStaff as ObservableCollection<StaffResponse> ?? new ObservableCollection<StaffResponse>(allStaff);

            // var allStaff = await _apiService.GetStelexi();
            //foreach (var stelexos in allStaff)
            //{
            //    var stelexosDto = new StelexosDto
            //    {
            //        FullName = stelexos.FullName,
            //        Age = stelexos.Age,
            //        Id = stelexos.Id,
            //        DtoPlaceName = stelexos.PlaceName,
            //        Tel = stelexos.Tel,
            //        Thesi = stelexos.Thesi,
            //    };
            //    AllStaff.Add(stelexosDto);
            //}

            OnPropertyChanged(nameof(AllStaff));
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading staff: {ex.Message}");
        }
    }

    public async Task<IEnumerable<StaffResponse>> GetAllStaff()
    {
        return await _staffService.GetStelexi(null, new());
    }

    public async Task<IEnumerable<StaffResponse>> GetOmadarxesSeKoinotita(KoinotitaDtoBase koinotitaDto)
    {
        return await _staffService.GetStelexoiAnaXwro(koinotitaDto.Name, new());
    }

    public async Task<IEnumerable<StaffResponse>> GetAllKoinotarxes()
    {
        return await _staffService.GetStelexi(Thesi.Koinotarxis, new());
    }

    public async Task<IEnumerable<StaffResponse>> GetAllOmadarxes()
    {
        return await _staffService.GetStelexi(Thesi.Omadarxis, new());
    }

    public async Task<IEnumerable<StaffResponse>> GetAllTomearxes()
    {
        return await _staffService.GetStelexi(Thesi.Tomearxis, new());
    }

    public async Task<IEnumerable<StaffResponse>> GetOmadarxesSeTomea(TomeasDtoBase tomeasDto)
    {
        return await _staffService.GetStelexoiAnaXwro(tomeasDto.Name, new());

    }

    public async Task<IEnumerable<StaffResponse>> GetKoinotarxesSeTomea(TomeasDtoBase tomeasDto)
    {
        return await _staffService.GetStelexoiAnaXwro(tomeasDto.Name, new());
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}