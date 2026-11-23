using StelexarasApp.Library.Dtos.People;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StelexarasApp.Mobile.ViewModels.TeamsViewModels
{
    public class KoinotitaViewModel : INotifyPropertyChanged
    {
        private readonly IChildrenService _childrenService;
        private readonly ITeamsService _teamsService;
        public ObservableCollection<string> Skines { get; set; }
        public KoinotitaResponse? Koinotita { get; set; }

        public KoinotitaViewModel(IChildrenService childrenService, ITeamsService teamsService)
        {
            _childrenService = childrenService;
            _teamsService = teamsService;

            Skines = [];
            Koinotita = new KoinotitaResponse();
            LoadSkinesKoinotitas();
        }

        public async Task<bool> AddChildAsync(string fullName, string HouseName, int age, Sex sex, ChildType ChildType)
        {
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(HouseName))
            {
                return false;
            }

            var child = new CreateChildRequest
            {
                HouseName = HouseName,
                Age = age,
                IsOnLeave = false,
                Sex = sex,
                FirstName = fullName?.Split(' ').FirstOrDefault() ?? string.Empty,
                LastName = fullName?.Split(' ').LastOrDefault() ?? string.Empty,
                ParentTel = string.Empty
            };

            child.LastName = fullName?.Split(' ').LastOrDefault() ?? string.Empty;
            child.FirstName = fullName?.Substring(0, fullName.Length - child.LastName.Length).Trim() ?? string.Empty;

            if (ChildType == ChildType.Ekpaideuomenos)
            {
                child.ChildType = ChildType.Ekpaideuomenos;
            }

            var result = await _childrenService.CreateChildInService(child);

            if (result.IsSuccess)
            {
                OnPropertyChanged(nameof(Skines));
                return true;
            }

            return false;
        }

        public async Task<bool> DeleteChildAsync(string childId)
        {
            if (childId == null)
                return false;

            var result = await _childrenService.DeleteChildInService(int.Parse(childId));
            if (result.IsSuccess)
            {
                OnPropertyChanged(nameof(Skines));
                return true;
            }

            return false;
        }

        private async void LoadSkinesKoinotitas()
        {
            var skines = await _teamsService.GetSkinesAnaKoinotitaNameInService(null, Koinotita!.Name);
            foreach (var skini in skines)
                Skines.Add(skini.Name);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task<bool> AddKoinotita(CreateKoinotitaRequest koinotita)
        {
            var result = await _teamsService.AddKoinotitaInService(koinotita);
            if (result.IsSuccess)
            {
                OnPropertyChanged(nameof(Skines));
                return true;
            }
            return false;
        }
    }
}
