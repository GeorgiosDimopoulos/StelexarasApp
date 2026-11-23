using System.ComponentModel;
using System.Windows.Input;

namespace StelexarasApp.Mobile.ViewModels.PeopleViewModels
{
    public class ChildInfoViewModel : INotifyPropertyChanged
    {
        private readonly IChildrenService _childrenService;
        private ICommand SaveChildCommand { get; }

        public ChildResponse childDto { get; set; } = new ChildResponse();
        public string HouseName { get; set; }
        public string StatusMessage { get; set; } = string.Empty;

        public ChildInfoViewModel(ChildResponse childDto, IChildrenService peopleService, string skini)
        {
            childDto = childDto;
            _childrenService = peopleService;
            SaveChildCommand = new Command(async () => await OnSaveChild());
            HouseName = skini;
        }

        public async Task<bool> DeleteChildAsync(int id)
        {
            var result = await _childrenService.DeleteChildInService(id);
            if (result.IsSuccess)
            {
                StatusMessage = "Delete successful";
                return true;
            }
            else
            {
                StatusMessage = result.Errors.FirstOrDefault()?.Message ?? "Delete failed";
                return false;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public async Task<bool> OnSaveChild()
        {
            var childToUpdate = new UpdateChildRequest
            {
                FirstName = childDto.FirstName,
                Sex = childDto.Sex,
                LastName = childDto.LastName,
                Age = childDto.Age,
                HouseName = HouseName
            };
            var result = await _childrenService.UpdateChildInService(childDto.Id, childToUpdate);
            if (!result.IsSuccess)
            {
                StatusMessage = result.Errors.FirstOrDefault()?.Message ?? "Save failed";
                return false;
            }
            StatusMessage = "Save successful";
            OnPropertyChanged(nameof(HouseName));
            OnPropertyChanged(nameof(childDto));
            return true;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
