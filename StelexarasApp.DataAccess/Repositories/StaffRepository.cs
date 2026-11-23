using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace StelexarasApp.DataAccess.Repositories;

public class StaffRepository(AppDbContext dbContext, ILoggerFactory loggerFactory) : IStaffRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly ILogger<StaffRepository> _logger = loggerFactory.CreateLogger<StaffRepository>();

    public async Task<IEnumerable<IStaff>> GetStelexiInDb(Thesi? thesi, StaffQueryParameters? queryParameters)
    {
        try
        {
            var stelexi = new List<IStaff>();

            switch (thesi)
            {
                case Thesi.Omadarxis:
                    var omadarxes = await GetOmadarxesAnaXwro(null, queryParameters as OmadarxisQueryParameters);
                    stelexi.AddRange(omadarxes);
                    break;
                case Thesi.Koinotarxis:
                    var koinotarxes = await GetKoinotarxesAnaXwro(null, queryParameters as KoinotarxisQueryParameters);
                    stelexi.AddRange(koinotarxes);
                    break;
                case Thesi.Tomearxis:
                    var tomearxes = await GetTomearxes(queryParameters as TomearxisQueryParameters);
                    stelexi.AddRange(tomearxes);
                    break;
                case Thesi.Ekpaideutis:
                    var ekpaideutes = await _dbContext.Ekpaideutes.AsNoTracking().ToListAsync();
                    stelexi.AddRange(ekpaideutes);
                    break;
                case Thesi.Anwtatos:
                    var anotata = await _dbContext.Anwtata.AsNoTracking().ToListAsync();
                    stelexi.AddRange(anotata);
                    break;
                case null:
                case Thesi.None:
                default:
                    break;
            }

            return stelexi;
        }
        catch (Exception ex)
        {
            LogFileWriter.WriteToLog($"{ex.Message}, {ex.InnerException}", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return [];
        }
    }

    public async Task<IEnumerable<IStaff>> GetStelexoiAnaXwroInDb(string? PlaceName, StaffQueryParameters? queryParameters)
    {
        try
        {
            var stelexi = new List<IStaff>();

            var omadarxes = await GetOmadarxesAnaXwro(PlaceName, queryParameters as OmadarxisQueryParameters);
            stelexi.AddRange(omadarxes);

            var koinotarxes = await GetKoinotarxesAnaXwro(PlaceName, queryParameters as KoinotarxisQueryParameters);
            stelexi.AddRange(koinotarxes);

            var tomearxes = await GetTomearxes(queryParameters as TomearxisQueryParameters);
            stelexi.AddRange(tomearxes);

            var ekpaideutes = await _dbContext.Ekpaideutes.AsNoTracking().ToListAsync();
            stelexi.AddRange(ekpaideutes);

            return stelexi;
        }
        catch (Exception ex)
        {
            LogFileWriter.WriteToLog($"{ex.Message}, {ex.InnerException}", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return [];
        }
    }

    public async Task<IStaff> GetStelexosByIdInDb(Thesi thesi, int id)
    {
        if (thesi == Thesi.Ekpaideutis)
        {
            var ekpaideutis = await _dbContext.Ekpaideutes!.FirstOrDefaultAsync(e => e.Id == id);
            if (ekpaideutis != null)
                return ekpaideutis;
        }
        if (thesi == Thesi.Anwtatos)
        {
            var anwtatos = await _dbContext.Anwtata!.FirstOrDefaultAsync(e => e.Id == id);
            if (anwtatos != null)
                return anwtatos;
        }
        if (thesi == Thesi.Omadarxis)
        {
            var omadarxis = await _dbContext.Omadarxes!.FirstOrDefaultAsync(o => o.Id == id);
            if (omadarxis != null)
                return omadarxis;
        }
        if (thesi == Thesi.Koinotarxis)
        {
            var koinotarxis = await _dbContext.Koinotarxes!.FirstOrDefaultAsync(k => k.Id == id);
            if (koinotarxis != null)
                return koinotarxis;
        }
        if (thesi == Thesi.Tomearxis)
        {
            var tomearxis = await _dbContext.Tomearxes!.FirstOrDefaultAsync(t => t.Id == id);
            if (tomearxis != null)
                return tomearxis;
        }

        return null!;
    }

    public async Task<IStaff> GetStelexosByNameInDb(Thesi thesi, string name, StaffQueryParameters? StaffQueryParameters)
    {
        try
        {
            // ToDo: implement it
            if (StaffQueryParameters?.IncludePlace == true)
            {
            }

            switch (thesi)
            {
                case Thesi.Omadarxis:
                    var omadarxis = await _dbContext.Omadarxes!.FirstOrDefaultAsync(e => e.LastName == name);
                    if (omadarxis != null)
                        return omadarxis;
                    break;
                case Thesi.Koinotarxis:
                    var koinotarxis = await _dbContext.Koinotarxes!.FirstOrDefaultAsync(e => e.LastName == name);
                    if (koinotarxis != null)
                        return koinotarxis;
                    break;
                case Thesi.Tomearxis:
                    var tomearxis = await _dbContext.Tomearxes!.FirstOrDefaultAsync(e => e.LastName == name);
                    if (tomearxis != null)
                        return tomearxis;
                    break;
                case Thesi.Ekpaideutis:
                    var ekpaideutis = await _dbContext.Ekpaideutes!.FirstOrDefaultAsync(e => e.LastName == name);
                    if (ekpaideutis != null)
                        return ekpaideutis;
                    break;
                case Thesi.Anwtatos:
                    var anwtatos = await _dbContext.Anwtata!.FirstOrDefaultAsync(e => e.LastName == name);
                    if (anwtatos != null)
                        return anwtatos;
                    break;
                default:
                    break;
            }

            IQueryable<IStaff> query = _dbContext.Omadarxes!.Cast<IStaff>()
                    .Concat(_dbContext.Koinotarxes!.Cast<IStaff>())
                    .Concat(_dbContext.Tomearxes!.Cast<IStaff>());
            return await query.FirstOrDefaultAsync(e => e.LastName == name) ?? null!;
        }
        catch (Exception ex)
        {
            ExceptionHelper.HandleDatabaseExceptionAsync(ex, System.Reflection.MethodBase.GetCurrentMethod()!.Name, _logger);
            return null!;
        }
    }

    public async Task<bool> DeleteStelexosInDb(int id)
    {
        var isInMemoryDatabase = _dbContext.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        using var transaction = isInMemoryDatabase ? null : await _dbContext.Database.BeginTransactionAsync();

        try
        {
            var omadarxis = await _dbContext.Omadarxes.FindAsync(id);
            if (omadarxis != null)
                _dbContext.Omadarxes.Remove(omadarxis);
            var koinotarxis = await _dbContext.Koinotarxes.FindAsync(id);
            if (koinotarxis != null)
                _dbContext.Koinotarxes.Remove(koinotarxis);
            var tomearxis = await _dbContext.Tomearxes.FindAsync(id);
            if (tomearxis != null)
                _dbContext.Tomearxes.Remove(tomearxis);
            var ekpaideutis = await _dbContext.Ekpaideutes.FindAsync(id);
            if (ekpaideutis != null)
                _dbContext.Ekpaideutes.Remove(ekpaideutis);

            var changes = await _dbContext.SaveChangesAsync();
            if (transaction != null)
                await transaction.CommitAsync();
            return changes > 0;
        }
        catch (Exception ex)
        {
            if (transaction != null)
                await transaction.RollbackAsync();
            ExceptionHelper.HandleDatabaseExceptionAsync(ex, System.Reflection.MethodBase.GetCurrentMethod()!.Name, _logger);
            return false;
        }
    }

    public async Task<bool> UpdateStelexosInDb(int id, IStaff stelexos)
    {
        var isInMemoryDatabase = _dbContext.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        using var transaction = isInMemoryDatabase ? null : await _dbContext.Database.BeginTransactionAsync();

        var existingStelexos = await GetStelexosByIdInDb(stelexos.Thesi, id);
        if (existingStelexos == null)
            return false;

        existingStelexos.PlaceName = stelexos.PlaceName;
        existingStelexos.LastName = stelexos.LastName;
        existingStelexos.FirstName = stelexos.FirstName;
        existingStelexos.Tel = stelexos.Tel;
        existingStelexos.Age = stelexos.Age;
        existingStelexos.Sex = stelexos.Sex;

        try
        {
            switch (stelexos.Thesi)
            {
                case Thesi.Omadarxis:
                    if (_dbContext.Omadarxes == null)
                        return false;
                    _dbContext.Omadarxes.Update((Omadarxis)existingStelexos);
                    break;
                case Thesi.Koinotarxis:
                    if (_dbContext.Koinotarxes == null)
                        return false;
                    _dbContext.Koinotarxes.Update((Koinotarxis)existingStelexos);
                    break;
                case Thesi.Tomearxis:
                    if (_dbContext.Tomearxes == null)
                        return false;
                    _dbContext.Tomearxes.Update((Tomearxis)existingStelexos);
                    break;
                case Thesi.Ekpaideutis:
                    if (_dbContext.Ekpaideutes == null)
                        return false;
                    _dbContext.Ekpaideutes.Update((Ekpaideutis)existingStelexos);
                    break;
                case Thesi.None:
                    break;
                default:
                    throw new ArgumentException("Invalid Thesi value!", nameof(existingStelexos.Thesi));
            }

            var changes = await _dbContext.SaveChangesAsync();
            if (transaction != null)
                await transaction.CommitAsync(); return changes > 0;
        }
        catch (Exception ex)
        {
            if (transaction != null)
                await transaction.RollbackAsync();
            ExceptionHelper.HandleDatabaseExceptionAsync(ex, System.Reflection.MethodBase.GetCurrentMethod()!.Name, _logger);
            return false;
        }
    }

    public async Task<bool> AddStelexosInDb(IStaff stelexos)
    {
        var PlaceName = stelexos.PlaceName;

        switch (stelexos.Thesi)
        {
            case Thesi.None:
                break;
            case Thesi.Omadarxis:
                var existingSkini = await _dbContext.Skines.FirstOrDefaultAsync(s => s.Name == PlaceName);
                if (existingSkini == null)
                    return false;

                ((Omadarxis)stelexos).Skini = existingSkini;
                await _dbContext.Omadarxes.AddAsync((Omadarxis)stelexos);
                await _dbContext.SaveChangesAsync();

                existingSkini.OmadarxisId = ((Omadarxis)stelexos).Id;
                break;
            case Thesi.Koinotarxis:
                var existingKoinotita = await _dbContext.Koinotites.FirstOrDefaultAsync(s => s.Name == PlaceName);
                if (existingKoinotita == null)
                {
                    return false;
                }

                ((Koinotarxis)stelexos).Koinotita = existingKoinotita;
                await _dbContext.Koinotarxes.AddAsync((Koinotarxis)stelexos);
                await _dbContext.SaveChangesAsync();

                existingKoinotita.KoinotarxisId = ((Koinotarxis)stelexos).Id;
                break;
            case Thesi.Tomearxis:
                var existingTomeas = await _dbContext.Tomeis.FirstOrDefaultAsync(s => s.Name == PlaceName);
                if (existingTomeas == null)
                {
                    return false;
                }

                ((Tomearxis)stelexos).Tomeas = existingTomeas;
                await _dbContext.Tomearxes.AddAsync((Tomearxis)stelexos);
                await _dbContext.SaveChangesAsync();

                existingTomeas.TomearxisId = ((Tomearxis)stelexos).Id;
                break;
            case Thesi.Ekpaideutis:
                await _dbContext.Ekpaideutes.AddAsync((Ekpaideutis)stelexos);
                break;
            default:
                break;
        }

        await _dbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> HasPlaceAnotherStelexosInDb(Thesi thesi, int stelexosId, string placeName)
    {
        if (thesi == Thesi.Omadarxis)
        {
            return await _dbContext.Omadarxes.AnyAsync(o => o.PlaceName.Equals(placeName) && o.Id != stelexosId);
        }
        if (thesi == Thesi.Koinotarxis)
        {
            return await _dbContext.Koinotarxes.AnyAsync(o => o.PlaceName.Equals(placeName) && o.Id != stelexosId);
        }
        if (thesi == Thesi.Tomearxis)
        {
            return await _dbContext.Tomearxes.AnyAsync(o => o.PlaceName.Equals(placeName) && o.Id != stelexosId);
        }
        return false;
    }

    private async Task<IEnumerable<Omadarxis>> GetOmadarxesAnaXwro(string? PlaceName, OmadarxisQueryParameters? omadarxisQueryParameters)
    {
        var omadarxes = _dbContext.Omadarxes.AsQueryable();

        if (omadarxisQueryParameters?.IncludeChildren == true && string.IsNullOrWhiteSpace(PlaceName))
            return await omadarxes.Include(om => om.Skini.Children).ToListAsync();

        if (string.IsNullOrWhiteSpace(PlaceName))
            return await omadarxes.ToListAsync();

        if (omadarxisQueryParameters?.IncludeChildren == true)
        {
            omadarxes = omadarxes.Include(om => om.Skini.Children);
        }
        if (omadarxisQueryParameters?.IncludePlace == true)
        {
            omadarxes = omadarxes.Include(om => om.Skini);
        }

        var isXwrosAnKoinotita = await _dbContext.Koinotites!.AnyAsync(k => k.Name.Equals(PlaceName));
        if (isXwrosAnKoinotita)
        {
            return await omadarxes.Where(om => om.Skini.Koinotita.Name.Equals(PlaceName))
                                  .ToListAsync();
        }
        else
        {
            var isXwrosATomeas = await _dbContext.Tomeis!.AnyAsync(t => t.Name.Equals(PlaceName));
            if (isXwrosATomeas)
            {
                return await omadarxes.Where(sk => sk.Skini.Koinotita.Tomeas.Name.Equals(PlaceName))
                                      .ToListAsync();
            }
        }

        return await _dbContext.Omadarxes.ToListAsync();
    }

    private async Task<IEnumerable<Koinotarxis>> GetKoinotarxesAnaXwro(string? PlaceName, KoinotarxisQueryParameters? parameters)
    {
        var query = _dbContext.Koinotarxes.AsQueryable();

        if (parameters?.IncludePlace == true)
        {
            query = query.Include(k => k.Koinotita);
        }
        if (parameters?.IncludeTomeas == true)
        {
            query = query.Include(k => k.Koinotita).ThenInclude(k => k.Tomeas);
        }

        if (string.IsNullOrEmpty(PlaceName))
        {
            return await query.AsNoTracking().ToListAsync();
        }

        var isXwrosAnTomeas = _dbContext.Tomeis!.Any(k => k.Name.Equals(PlaceName));
        if (isXwrosAnTomeas)
        {
            return await query.Where(k => k.Koinotita.Tomeas.Name == PlaceName)
                              .AsNoTracking()
                              .ToListAsync();
        }

        return await query.Where(k => k.PlaceName.Equals(PlaceName))
                          .AsNoTracking()
                          .ToListAsync();
    }

    private async Task<IEnumerable<Tomearxis>> GetTomearxes(TomearxisQueryParameters? tomearxisQueryParameters)
    {
        var query = _dbContext.Tomearxes.AsQueryable();

        if (tomearxisQueryParameters?.IncludePlace == true)
        {
            query = query.Include(t => t.PlaceName);
        }
        return await query.AsNoTracking().ToListAsync();
    }

}
