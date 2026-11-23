using Microsoft.AspNetCore.Mvc;
using Refit;
using StelexarasApp.Library.Dtos.People.Staff;
using StelexarasApp.Library.Models.Atoma.Staff;
using StelexarasApp.Library.QueryParameters.People;

namespace StelexarasApp.Application.ApiClients;

public interface IStaffApi
{
    [Get("/Stelexi")]
    Task<IEnumerable<StaffResponse>> GetStaff([FromQuery] Thesi? thesi, [Query] StaffQueryParameters StaffQueryParameters);

    [Get("/Stelexi/Stelexos/{name}")]
    Task<IEnumerable<StaffResponse>> GetStaffByXwro([FromQuery] string name, [Query] StaffQueryParameters StaffQueryParameters);

    [Get("/Stelexi/Stelexos/{id}")]
    Task<StaffResponse> GetStaffById([Query] Thesi thesi, int id, [Query] StaffQueryParameters StaffQueryParameters);

    [Get("/Stelexi/StelexosByName")]
    Task<StaffResponse> GetStaffByName([Query] Thesi thesi, [Query] string name, [Query] StaffQueryParameters StaffQueryParameters);

    [Post("/Stelexi/Stelexos")]
    Task PostStaff([Body] CreateStaffRequest stelexosDto);

    [Delete("/Stelexi/Stelexos/{id}")]
    Task DeleteStaff(int id);

    [Put("/Stelexi/Stelexos/{id}")]
    Task UpdateStaff(int id, [Body] UpdateStaffRequest stelexosDto);
}
