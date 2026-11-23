using FluentResults;

namespace StelexarasApp.Services.Interfaces.People;

public interface IStaffService
{
    Task<IEnumerable<StaffResponse>> GetStaff(Thesi? thesi, StaffQueryParameters StaffQueryParameters);
    Task<IEnumerable<StaffResponse>> GetStaffByPlace(string place, StaffQueryParameters StaffQueryParameters);
    Task<Result<StaffResponse>> GetStaffByName(Thesi thesi, string name, StaffQueryParameters StaffQueryParameters);
    Task<Result<StaffResponse>> GetStaffById(Thesi thesi, int id, StaffQueryParameters StaffQueryParameters);

    Task<Result> CreateStaff(CreateStaffRequest entity);
    Task<Result> UpdateStaff(int id, UpdateStaffRequest entity);
    Task<Result> DeleteStaff(int id);
}