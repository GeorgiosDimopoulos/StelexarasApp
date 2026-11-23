using AutoMapper;
using FluentResults;
using FluentValidation;

namespace StelexarasApp.Services.Services;

public class StaffService : IStaffService
{
    private readonly IStaffRepository _stelexiRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<StaffDtoBase> _stelexosValidator;

    public StaffService(IMapper mapper, IStaffRepository stelexiRepository, IValidator<StaffDtoBase> stelexosValidator)
    {
        _stelexosValidator = stelexosValidator;
        _mapper = mapper;
        _stelexiRepository = stelexiRepository;
    }

    public async Task<IEnumerable<StaffResponse>> GetStaff(Thesi? thesi, StaffQueryParameters? StaffQueryParameters)
    {
        var stelexosInDb = await _stelexiRepository.GetStelexiInDb(thesi, StaffQueryParameters);
        if (stelexosInDb is null || !stelexosInDb.Any())
            return new List<StaffResponse>();
        var stelexosInService = _mapper.Map<IEnumerable<StaffResponse>>(stelexosInDb);
        if (!stelexosInService.Any())
        {
            LogFileWriter.WriteToLog("No stelexos found", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return new List<StaffResponse>();
        }
        return stelexosInService;
    }

    public async Task<IEnumerable<StaffResponse>> GetStaffByPlace(string? place, StaffQueryParameters? StaffQueryParameters)
    {
        var stelexosInDb = await _stelexiRepository.GetStelexoiAnaXwroInDb(place, StaffQueryParameters);
        if (stelexosInDb is null)
            return new List<StaffResponse>();
        var stelexosInService = _mapper.Map<IEnumerable<StaffResponse>>(stelexosInDb);
        if (stelexosInService is null)
        {
            LogFileWriter.WriteToLog("No stelexos found", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return new List<StaffResponse>();
        }
        return stelexosInService;
    }

    public async Task<Result<StaffResponse>> GetStaffById(Thesi thesi, int id, StaffQueryParameters StaffQueryParameters)
    {
        var stelexosInDb = await _stelexiRepository.GetStelexosByIdInDb(thesi, id);
        if (stelexosInDb is null)
            return Result.Fail("Stelexos not found");

        var stelexosInService = _mapper.Map<StaffResponse>(stelexosInDb);
        if (stelexosInService is null)
        {
            LogFileWriter.WriteToLog("Stelexos not found", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return Result.Fail("Stelexos not found");
        }
        return Result.Ok(stelexosInService);
    }

    public async Task<Result<StaffResponse>> GetStaffByName(Thesi thesi, string n, StaffQueryParameters StaffQueryParameters)
    {
        var stelexosInDb = await _stelexiRepository.GetStelexosByNameInDb(thesi, n, StaffQueryParameters);
        if (stelexosInDb is null)
            return Result.Fail("Stelexos not found");

        var stelexosInService = _mapper.Map<StaffResponse>(stelexosInDb);
        if (stelexosInService is null)
        {
            LogFileWriter.WriteToLog("Stelexos not found", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return Result.Fail("Stelexos not found");
        }
        return Result.Ok(stelexosInService);
    }

    public async Task<Result> CreateStaff(CreateStaffRequest stelexosDto)
    {
        if (stelexosDto is null)
            return Result.Fail("Invalid Stelexos data");

        var stelexosResult = await _stelexosValidator.ValidateAsync(stelexosDto);

        if (!stelexosResult.IsValid)
        {
            LogFileWriter.WriteToLog("StelexosDto is not valid to be added", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return Result.Fail("StelexosDto is not valid to be added");
        }

        IStaff stelexosEntity;
        switch (stelexosDto.Thesi)
        {
            case Thesi.Omadarxis:
                stelexosEntity = _mapper.Map<Omadarxis>(stelexosDto);
                break;
            case Thesi.Koinotarxis:
                stelexosEntity = _mapper.Map<Koinotarxis>(stelexosDto);
                break;
            case Thesi.Tomearxis:
                stelexosEntity = _mapper.Map<Tomearxis>(stelexosDto);
                break;
            case Thesi.Ekpaideutis:
                stelexosEntity = _mapper.Map<Ekpaideutis>(stelexosDto);
                break;
            case Thesi.None:
                throw new ArgumentException("Thesi cannot be None!", nameof(stelexosDto.Thesi));
            default:
                stelexosEntity = _mapper.Map<IStaff>(stelexosDto);
                break;
        }

        if (stelexosEntity == null)
        {
            LogFileWriter.WriteToLog("stelexosEntity is null", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            ArgumentNullException argumentNullException = new(nameof(stelexosEntity), "Mapping failed");
            throw argumentNullException;
        }

        var result = await _stelexiRepository.AddStelexosInDb(stelexosEntity);
        if (result)
        {
            LogFileWriter.WriteToLog("Stelexos added successfully", System.Reflection.MethodBase.GetCurrentMethod()!.Name, CrudType.Create);
            return Result.Ok();
        }
        else
        {
            LogFileWriter.WriteToLog("Failed to add Stelexos", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return Result.Fail("Failed to add Stelexos");
        }
    }

    public async Task<Result> DeleteStaff(int id)
    {
        var result = await _stelexiRepository.DeleteStelexosInDb(id);
        if (result)
        {
            LogFileWriter.WriteToLog("Stelexos deleted successfully", System.Reflection.MethodBase.GetCurrentMethod()!.Name, CrudType.Delete);
            return Result.Ok();
        }
        else
        {
            LogFileWriter.WriteToLog("Failed to delete Stelexos", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return Result.Fail("Failed to delete Stelexos");
        }
    }

    public async Task<Result> UpdateStaff(int id, UpdateStaffRequest entity)
    {
        _stelexosValidator.ValidateAndThrow(entity);
        var stelexosInDb = await _stelexiRepository.GetStelexosByIdInDb(entity.Thesi, id);
        if (stelexosInDb == null)
        {
            LogFileWriter.WriteToLog("Stelexos not found", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return Result.Fail("Stelexos not found");
        }

        if (stelexosInDb.PlaceName != entity.PlaceName)
        {
            var canOmadarxisSkiniChange = await MoveStelexosToAnotherPlaceInService(stelexosInDb.Id, entity.Thesi, entity.PlaceName);
            if (canOmadarxisSkiniChange.IsFailed)
            {
                LogFileWriter.WriteToLog($"Failed to move stelexos to another place: {canOmadarxisSkiniChange.Errors.First().Message}", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
                return canOmadarxisSkiniChange;
            }
        }

        var stelexosEntity = _mapper.Map(entity, stelexosInDb);
        var result = await _stelexiRepository.UpdateStelexosInDb(id, stelexosEntity);
        if (result)
        {
            LogFileWriter.WriteToLog("Stelexos updated successfully", System.Reflection.MethodBase.GetCurrentMethod()!.Name, CrudType.Update);
            return Result.Ok();
        }
        else
        {
            LogFileWriter.WriteToLog("Failed to update Stelexos", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
            return Result.Fail("Failed to update Stelexos");
        }
    }

    private async Task<Result> MoveStelexosToAnotherPlaceInService(int id, Thesi thesi, string HouseName)
    {
        var occupied = await _stelexiRepository.HasPlaceAnotherStelexosInDb(thesi, id, HouseName);
        if (!occupied)
            return Result.Ok();

        LogFileWriter.WriteToLog("Failed to move Stelexos, already another Stelexos in the place", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
        return Result.Fail("Failed to move Stelexos, already another Stelexos in the place");
    }
}
