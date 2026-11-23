using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace StelexarasApp.DataAccess.Repositories;

public class ChildRepository(AppDbContext dbContext, ILoggerFactory loggerFactory) : IChildRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly ILogger<ChildRepository> _logger = loggerFactory.CreateLogger<ChildRepository>();

    public async Task<IEnumerable<Child>> GetChildrenInSkiniIdFromDb(int id, ChildQueryParameters queryParameters)
    {
        IQueryable<Child> query = _dbContext.Children.Include(p => p.Parent);

        if (queryParameters.IsGone)
            query = query.Where(p => p.IsGone);

        if (queryParameters.IncludeHouse)
            query = query.Include(p => p.Skini);
        query = query.Where(p => p.SkiniId == id);

        return await query.ToListAsync();
    }

    public async Task<Child> GetChildByIdFromDb(int id, ChildQueryParameters queryParameters)
    {
        if (_dbContext.Children is null || _dbContext.Children.Count() == 0)        
            return null!;
        

        IQueryable<Child> query = _dbContext.Children.Include(p => p.Parent);

        if (queryParameters.IsGone)
            query = query.Where(p => p.IsGone);
        if (queryParameters.IncludeHouse)        
            query = query.Include(p => p.Skini);
        

        var child = await query.FirstOrDefaultAsync(p => p.Id == id);
        return child ?? null!;
    }

    public async Task<Child> GetChildByNameFromDb(string fullName, ChildQueryParameters queryParameters)
    {
        if (_dbContext.Children is null || _dbContext.Children.Count() == 0)        
            return null!;
        

        IQueryable<Child> query = _dbContext.Children.Include(p => p.Parent);
        if (queryParameters.IsGone)
            query = query.Where(p => p.IsGone);
        if (queryParameters.IncludeHouse)        
            query = query.Include(p => p.Skini);
        

        // ToDo: fix, so if fullname contains LastName in query, not if it is equal
        var child = await query.FirstOrDefaultAsync(p => p.LastName == fullName);
        return child!;
    }

    public async Task<IEnumerable<Child>> GetChildrenByNameFromDb(string name, ChildQueryParameters queryParameters)
    {
        if (_dbContext.Children == null)
            return [];

        IQueryable<Child> query = _dbContext.Children.Include(p => p.Parent).Where(p => p.LastName.Contains(name) || p.FirstName.Contains(name));

        if (queryParameters.IncludeHouse)
            query = query.Include(p => p.Skini);

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Child>> GetChildrenFromDb(ChildType? type, ChildQueryParameters queryParameters)
    {
        if (_dbContext.Children == null)
            return null!;

        IQueryable<Child> query = _dbContext.Children.Include(p => p.Parent);
        if (queryParameters.IncludeHouse)
            query = query.Include(p => p.Skini);
        if (queryParameters.IsGone)
            query = query.Where(p => p.IsGone);

        if (type.HasValue)
            query = query.Where(p => p.ChildType == type.Value);
        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Child>> GetChildrenInSkiniFromDb(string HouseName, ChildQueryParameters queryParameters)
    {
        var skini = await _dbContext.Skines
            .Include(s => s.Children)
            .FirstAsync(s => s.Name == HouseName);
        return await _dbContext.Children.Include(p => p.Parent).Where(p => p.SkiniId == skini.Id).ToListAsync();
    }

    public async Task<IEnumerable<Child>> GetChildrenInSxoliFromDb(ChildQueryParameters queryParameters)
    {
        IQueryable<Child> query = _dbContext.Children.Include(p => p.Parent);

        if (queryParameters.IncludeHouse)
            query = query.Include(p => p.Skini);
        if (queryParameters.IsGone)
            query = query.Where(p => p.IsGone);
        query = query.Where(p => p.Age == 16);

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Child>> GetChildrenInKoinotitaNameFromDb(string n, ChildQueryParameters queryParameters)
    {
        IQueryable<Child> query = _dbContext.Children.Include(p => p.Parent);
        if (queryParameters.IncludeHouse)
            query = query.Include(p => p.Skini);
        query = query.Where(p => p.Skini.Koinotita.Name == n);
        return await query.ToListAsync();
    }


    public async Task<IEnumerable<Child>> GetChildrenInKoinotitaIdFromDb(int id, ChildQueryParameters queryParameters)
    {
        IQueryable<Child> query = _dbContext.Children.Include(p => p.Parent);
        if (queryParameters.IncludeHouse)
            query = query.Include(p => p.Skini);
        query = query.Where(p => p.Skini.Koinotita.Id == id);
        return await query.ToListAsync();
    }

    public async Task<bool> AddChildInSkini(Child child, string HouseName)
    {
        var isInMemoryDatabase = _dbContext.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        using var transaction = isInMemoryDatabase ? null : await _dbContext.Database.BeginTransactionAsync();

        try
        {
            if (child is null || _dbContext.Children is null)
            {
                _logger.LogWarning("Attempted to add a null child or this nullable Id");
                return false;
            }

            var existingSkini = await _dbContext.Skines.Include(sk => sk.Children).FirstOrDefaultAsync(sk => sk.Name.Equals(HouseName));
            if (existingSkini == null)
            {
                _logger.LogWarning("Skini with the given Id doesnt exist.");
                return false;
            }


            if (child.ChildType == ChildType.Kataskinotis && (existingSkini.OmadarxisId == null || existingSkini.OmadarxisId < 0))
            {
                _logger.LogWarning("Skini has no Omadarxis");
                return false;
            }

            if (existingSkini.Sex is null)
            {
                existingSkini.Sex = child.Sex;
            }

            else if (existingSkini.Sex != child.Sex)
            {
                _logger.LogWarning("Skini has different sex");
                return false;
            }

            child.SkiniId = existingSkini.Id;
            await UseExistingParentIfAny(child);

            await _dbContext!.Children!.AddAsync(child);
            await _dbContext.SaveChangesAsync();

            if (transaction != null)
                await transaction.CommitAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("Attempted to add Child, exception: " + ex.Message);
            LogFileWriter.WriteToLog($"{ex.Message}, {ex.InnerException}", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);

            if (transaction != null)
                await transaction.RollbackAsync();

            return false;
        }
    }

    public async Task<bool> UpdateChildInDb(int id, Child child)
    {
        var isInMemoryDatabase = _dbContext.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        using var transaction = isInMemoryDatabase ? null : await _dbContext.Database.BeginTransactionAsync();

        try
        {
            if (!await _dbContext.Children.AnyAsync(p => p.Id == id))
                return false;

            var oldSkiniId = await _dbContext.Children.Where(p => p.Id == id).Select(p => (int?)p.SkiniId).FirstOrDefaultAsync();
            if (oldSkiniId == null)
            {
                _logger.LogWarning("Skini with the given Id doesnt exist.");
                return false;
            }

            if (oldSkiniId != child.SkiniId && !await _dbContext.Children.AnyAsync(p => p.SkiniId == oldSkiniId))
            {
                var oldSkini = await _dbContext.Skines.FindAsync(oldSkiniId);
                if (oldSkini?.Children.Count == 0)
                {
                    oldSkini.Sex = null;
                    await _dbContext.SaveChangesAsync();
                }
            }

            child.Id = id;
            await UseExistingParentIfAny(child);
            _dbContext.Children.Update(child);
            await _dbContext.SaveChangesAsync();
            if (transaction != null)
                await transaction.CommitAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("Attempted to UpdateChildInDb, exception: " + ex.Message);
            LogFileWriter.WriteToLog($"{ex.Message}, {ex.InnerException}", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);

            if (transaction != null)
                await transaction.RollbackAsync();

            return false;
        }
    }

    private async Task UseExistingParentIfAny(Child child)
    {
        var phone = child.Parent?.Phone;
        if (string.IsNullOrWhiteSpace(phone))
            return;

        var existingParent = await _dbContext.Parents.FirstOrDefaultAsync(p => p.Phone == phone);
        if (existingParent is not null)
        {
            child.Parent = existingParent;
            child.ParentId = existingParent.Id;
        }
    }

    public async Task<bool> AddSkinesInDb(Skini skini)
    {
        var isInMemoryDatabase = _dbContext.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        using var transaction = isInMemoryDatabase ? null : await _dbContext.Database.BeginTransactionAsync();

        if (skini is null || _dbContext.Skines is null)
            return false;

        try
        {
            if (skini is null || string.IsNullOrEmpty(skini.Name) || skini.Id > 100)
            {
                _logger.LogWarning("Attempted to add a null skini ");
                return false;
            }

            _dbContext.Skines.Add(skini);
            await _dbContext.SaveChangesAsync();

            if (transaction != null)
            {
                await transaction.CommitAsync();
            }
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("Attempted to AddSkinesInDb, exception: " + ex.Message);
            LogFileWriter.WriteToLog($"{ex.Message}, {ex.InnerException}", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);

            if (transaction != null)
            {
                await transaction.RollbackAsync();
            }
            return false;
        }
    }

    public async Task<bool> DeleteChildInDb(int id)
    {
        var isInMemoryDatabase = _dbContext.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        using var transaction = isInMemoryDatabase ? null : await _dbContext.Database.BeginTransactionAsync();

        if (_dbContext.Children == null)
            return false;

        try
        {
            if (id <= 0)
                return false;

            var existingChild = await _dbContext.Children.FindAsync(id);

            if (existingChild != null)
            {
                _dbContext.Children.Remove(existingChild);
                await _dbContext.SaveChangesAsync();
                if (transaction != null)
                {
                    await transaction.CommitAsync();
                }
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError("Attempted to DeleteChildInDb, exception: " + ex.Message);
            LogFileWriter.WriteToLog($"{ex.Message}, {ex.InnerException}", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            if (transaction != null)
            {
                await transaction.RollbackAsync();
            }
            return false;
        }
    }

    public async Task<Skini> GetChildSkiniByNameFromDb(string HouseName)
    {
        return await _dbContext.Skines.FirstOrDefaultAsync(s => s.Name == HouseName) ?? null!;
    }
}
