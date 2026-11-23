namespace StelexarasApp.DataAccess.Repositories.IRepositories;

public interface IStaffRepository
{
    Task<IEnumerable<IStaff>> GetStelexiInDb(Thesi? thesi, StaffQueryParameters? queryParameters);
    Task<IEnumerable<IStaff>> GetStelexoiAnaXwroInDb(string? PlaceName, StaffQueryParameters? queryParameters);    
    Task<IStaff> GetStelexosByIdInDb(Thesi thesi, int id);
    Task<IStaff> GetStelexosByNameInDb(Thesi thesi, string name, StaffQueryParameters? StaffQueryParameters);
    
    Task<bool> AddStelexosInDb(IStaff stelexos);
    Task<bool> UpdateStelexosInDb(int id, IStaff stelexos);
    Task<bool> DeleteStelexosInDb(int id);

    Task<bool> HasPlaceAnotherStelexosInDb(Thesi thesi, int id, string newHouseName);
}