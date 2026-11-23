namespace StelexarasApp.DataAccess.Repositories.IRepositories;

public interface IChildRepository
{
    Task<Child> GetChildByIdFromDb(int id, ChildQueryParameters queryParameters);
    Task<Child> GetChildByNameFromDb(string name, ChildQueryParameters queryParameters);
    Task<Skini> GetChildSkiniByNameFromDb(string HouseName);

    Task<IEnumerable<Child>> GetChildrenInSkiniFromDb(string n, ChildQueryParameters childQueryParameters);
    Task<IEnumerable<Child>> GetChildrenInSkiniIdFromDb(int id, ChildQueryParameters childQueryParameters); 
    Task<IEnumerable<Child>> GetChildrenInKoinotitaIdFromDb(int id, ChildQueryParameters queryParameters);
    Task<IEnumerable<Child>> GetChildrenInKoinotitaNameFromDb(string n, ChildQueryParameters queryParameters);
    Task<IEnumerable<Child>> GetChildrenInSxoliFromDb(ChildQueryParameters queryParameters);
    Task<IEnumerable<Child>> GetChildrenFromDb(ChildType? type, ChildQueryParameters queryParameters);        
    Task<IEnumerable<Child>> GetChildrenByNameFromDb(string name, ChildQueryParameters queryParameters);

    Task<bool> AddChildInSkini(Child child, string skini);

    Task<bool> DeleteChildInDb(int id);

    Task<bool> UpdateChildInDb(int id, Child child);
}
