using Refit;
using StelexarasApp.Library.Dtos.People.Children;
using StelexarasApp.Library.QueryParameters.People;

namespace StelexarasApp.Application.ApiClients;

public interface IChildrenApi
{
    [Get("/Children")]
    Task<List<ChildResponse>> GetChildrenAsync([Query] ChildQueryParameters childQueryParameters);

    [Get("/Children/SearchByName/{name}")]
    Task<List<ChildResponse>> SearchChildrenByName(string name, [Query] ChildQueryParameters childQueryParameters);

    [Get("/Children/{id}")]
    Task<ChildResponse> GetChild(int id, [Query] ChildQueryParameters childQueryParameters);

    [Get("/Children/{name}")]
    Task<ChildResponse> GetChildByName(string name, [Query] ChildQueryParameters childQueryParameters);

    [Get("/Children/Koinotita/ById/{id}")]
    Task<List<ChildResponse>> GetChildrenByKoinotitaId(int id, [Query] ChildQueryParameters childQueryParameters);

    [Get("/Children/Koinotita/ByName/{name}")]
    Task<List<ChildResponse>> GetChildrenByKoinotitaName(string name, [Query] ChildQueryParameters childQueryParameters);

    [Get("/Children/BySkiniId/{id}")]
    Task<List<ChildResponse>> GetChildrenBySkiniId(int id, [Query] ChildQueryParameters childQueryParameters);

    [Post("/Children")]
    Task PostChild([Body] CreateChildRequest childDto);

    [Delete("/Children/{id}")]
    Task DeleteChild(int id);

    [Put("/Children/{id}")]
    Task UpdateChild(int id, [Body] UpdateChildRequest childDto);
}
