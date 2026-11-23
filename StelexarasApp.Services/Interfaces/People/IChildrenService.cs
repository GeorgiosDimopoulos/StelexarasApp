using FluentResults;

namespace StelexarasApp.Services.Interfaces.People;

public interface IChildrenService
{
    Task<Result<ChildResponse>> GetChildByIdInService(int id, ChildQueryParameters childQueryParameters);
    Task<Result<ChildResponse>> GetChildByNameInService(string name, ChildQueryParameters childQueryParameters);
    Task<IEnumerable<ChildResponse>> GetChildrenInService(ChildType? ChildType, ChildQueryParameters childQueryParameters);
    Task<IEnumerable<ChildResponse>> GetChildrenBySkiniInService(string skini, ChildQueryParameters childQueryParameters);
    Task<IEnumerable<ChildResponse>> GetChildrenBySkiniIdInService(int skiniId, ChildQueryParameters childQueryParameters);
    Task<IEnumerable<ChildResponse>> GetChildrenByKoinotitaNameInService(string koinotita, ChildQueryParameters childQueryParameters);
    Task<IEnumerable<ChildResponse>> GetChildrenByKoinotitaIdInService(int id, ChildQueryParameters childQueryParameters);
    Task<IEnumerable<ChildResponse>> GetChildrenBySxoliInService(ChildQueryParameters childQueryParameters);
    Task<IEnumerable<ChildResponse>> GetChildrenByNameInService(string name, ChildQueryParameters childQueryParameters);

    Task<Result> CreateChildInService(CreateChildRequest request);
    Task<Result> UpdateChildInService(int id, UpdateChildRequest request);
    Task<Result> DeleteChildInService(int id);
}
