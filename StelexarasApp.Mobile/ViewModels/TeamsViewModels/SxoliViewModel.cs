using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StelexarasApp.Mobile.ViewModels.TeamsViewModels
{
    public class SxoliViewModel : INotifyPropertyChanged
    {
        private readonly ITeamsService _teamsService;
        private readonly IChildrenService _childrenService;
        public List<string> SkinesNames { get; set; }

        public SxoliViewModel(ITeamsService teamsService, IChildrenService childrenService)
        {
            _teamsService = teamsService;
            _childrenService = childrenService;
            SkinesNames = new List<string>();
            LoadSkinesKoinotitas();
        }

        private async void LoadSkinesKoinotitas()
        {
            var skines = await _teamsService.GetSkinesAnaKoinotitaNameInService(new(), "Sxoli");
            foreach (var skini in skines)
                SkinesNames.Add(skini.Name);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task<bool> AddEkpaideuomenos(CreateChildRequest request)
        {
            var result = await _childrenService.CreateChildInService(request);

            if (result.IsSuccess)
            {
                OnPropertyChanged(nameof(SkinesNames));
                return true;
            }

            return false;
        }
    }
}
