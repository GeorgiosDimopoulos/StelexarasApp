namespace StelexarasApp.Services;

public interface IApiService
{
    Task<List<IStaff>> GetStelexi();
    Task CreateStelexos(IStaff stelexos);
    Task DeleteStelexos(int id);
    Task UpdateStelexos(IStaff stelexos);
}
