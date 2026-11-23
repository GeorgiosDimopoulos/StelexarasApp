using AutoMapper;
using FluentResults;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace StelexarasApp.Services.Services;

public class ChildrenService : IChildrenService
{
    private readonly ILogger<ChildrenService> _logger;
    private readonly IChildRepository _childRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<ChildDtoBase> _childValidator;

    public ChildrenService(
        IChildRepository childRepository,
        IMapper mapper,
        ILogger<ChildrenService> logger,
        IValidator<ChildDtoBase> childValidator)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _childValidator = childValidator ?? throw new ArgumentNullException(nameof(childValidator));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _childRepository = childRepository ?? throw new ArgumentNullException(nameof(childRepository));
    }

    public async Task<IEnumerable<ChildResponse>> GetChildrenByNameInService(string name, ChildQueryParameters childQueryParameters)
    {
        var children = await _childRepository.GetChildrenByNameFromDb(name, childQueryParameters);
        if (children == null)
            return Enumerable.Empty<ChildResponse>();

        var childrenResponse = _mapper.Map<IEnumerable<ChildResponse>>(children);
        if (childrenResponse == null)
            return null!;
        return childrenResponse;
    }

    public async Task<IEnumerable<ChildResponse>> GetChildrenByKoinotitaIdInService(int id, ChildQueryParameters childQueryParameters)
    {
        var children = await _childRepository.GetChildrenInKoinotitaIdFromDb(id, childQueryParameters);
        if (children == null)
            return Enumerable.Empty<ChildResponse>();

        var childrenResponse = _mapper.Map<IEnumerable<ChildResponse>>(children);
        if (childrenResponse == null)
            return null!;
        return childrenResponse;
    }

    public async Task<IEnumerable<ChildResponse>> GetChildrenByKoinotitaNameInService(string koinotitaName, ChildQueryParameters childQueryParameters)
    {
        var children = await _childRepository.GetChildrenInKoinotitaNameFromDb(koinotitaName, childQueryParameters);
        if (children == null)
            return Enumerable.Empty<ChildResponse>();

        var childrenResponse = _mapper.Map<IEnumerable<ChildResponse>>(children);
        if (childrenResponse == null)
            return null!;
        return childrenResponse;
    }

    public async Task<IEnumerable<ChildResponse>> GetChildrenBySkiniInService(string skini, ChildQueryParameters childQueryParameters)
    {
        var children = await _childRepository.GetChildrenInSkiniFromDb(skini, childQueryParameters);
        if (children == null)
            return Enumerable.Empty<ChildResponse>();

        var kataskinotes = children.OfType<Kataskinotis>().ToList();
        var kataskinotesResponse = _mapper.Map<IEnumerable<ChildResponse>>(kataskinotes);
        if (kataskinotesResponse == null)
            return null!;
        return kataskinotesResponse;
    }

    public async Task<IEnumerable<ChildResponse>> GetChildrenBySkiniIdInService(int skiniId, ChildQueryParameters childQueryParameters)
    {
        if (skiniId <= 0)
            return Enumerable.Empty<ChildResponse>();

        var children = await _childRepository.GetChildrenInSkiniIdFromDb(skiniId, childQueryParameters);
        if (children is null)
            return Enumerable.Empty<ChildResponse>();

        var kataskinotesResponse = _mapper.Map<IEnumerable<ChildResponse>>(children);
        if (kataskinotesResponse is null)
            return null!;

        return kataskinotesResponse;
    }

    public async Task<IEnumerable<ChildResponse>> GetChildrenBySxoliInService(ChildQueryParameters queryParameters)
    {
        var children = await _childRepository.GetChildrenInSxoliFromDb(queryParameters);
        if (children == null)
            return Enumerable.Empty<ChildResponse>();

        var kataskinotesResponse = _mapper.Map<IEnumerable<ChildResponse>>(children);
        if (kataskinotesResponse == null)
            return null!;
        return kataskinotesResponse;
    }

    public async Task<IEnumerable<ChildResponse>> GetChildrenInService(ChildType? ChildType, ChildQueryParameters queryParameters)
    {
        var children = await _childRepository.GetChildrenFromDb(ChildType, queryParameters);
        if (children == null)
            return Enumerable.Empty<ChildResponse>();

        var childrenresponse = _mapper.Map<IEnumerable<ChildResponse>>(children);
        if (childrenresponse == null)
            return null!;
        return childrenresponse;
    }

    public async Task<Result<ChildResponse>> GetChildByIdInService(int id, ChildQueryParameters queryParameters)
    {
        if (id <= 0)
            return Result.Fail<ChildResponse>("Invalid Child id");

        var child = await _childRepository.GetChildByIdFromDb(id, queryParameters);
        if (child == null)
            return Result.Fail<ChildResponse>("Child not found");

        return Result.Ok(_mapper.Map<ChildResponse>(child));
    }

    public async Task<Result<ChildResponse>> GetChildByNameInService(string name, ChildQueryParameters queryParameters)
    {
        Child child = await _childRepository.GetChildByNameFromDb(name, queryParameters);
        if (child == null)
            return Result.Fail<ChildResponse>("Child not found");

        return Result.Ok(_mapper.Map<ChildResponse>(child));
    }

    public async Task<Result> CreateChildInService(CreateChildRequest childDto)
    {
        if (childDto is null)
            return Result.Fail("Invalid Child data");
        if (string.IsNullOrEmpty(childDto.HouseName))
            return Result.Fail("House name is required");

        var validationResult = await _childValidator.ValidateAsync(childDto);
        if (!validationResult.IsValid)
        {
            return Result.Fail(validationResult.Errors.Select(x => x.ErrorMessage));
        }

        Child child = childDto.ChildType switch
        {
            ChildType.Kataskinotis => _mapper.Map<Kataskinotis>(childDto),
            ChildType.Ekpaideuomenos => _mapper.Map<Ekpaideuomenos>(childDto),
            _ => throw new ArgumentOutOfRangeException()
        };

        if (child == null)
            return Result.Fail("Failed to create Child");

        var res = await _childRepository.AddChildInSkini(child, childDto.HouseName);
        if (!res)
            return Result.Fail("Failed to create Child");

        return Result.Ok();
    }

    public async Task<Result> DeleteChildInService(int id)
    {
        var res = await _childRepository.DeleteChildInDb(id);
        if (!res)
            return Result.Fail("Failed to delete Child");

        return Result.Ok();
    }

    public async Task<Result> UpdateChildInService(int id, UpdateChildRequest childDto)
    {
        if (childDto == null)
            return Result.Fail("childDto was null");

        var validationResult = await _childValidator.ValidateAsync(childDto);

        if (!validationResult.IsValid)
            return Result.Fail(validationResult.Errors.Select(x => x.ErrorMessage));

        var childInDb = await _childRepository.GetChildByIdFromDb(id, new() { IncludeSkini = true });
        if (childInDb == null)
            return Result.Fail("Child not found");

        var newSkini = await _childRepository.GetChildSkiniByNameFromDb(childDto.HouseName);
        if (newSkini == null)
            return Result.Fail("Child new skini not found");

        if (childInDb.Skini.Name.Equals(newSkini.Name))
        {
            return Result.Fail("Child is already in the specified skini");
        }

        if (newSkini.Sex != null && newSkini.Sex != childDto.Sex)
        {
            return Result.Fail("Child should have same sex with the new skini");
        }
        newSkini.Sex = childDto.Sex;

        if (childInDb.ChildType == ChildType.Kataskinotis && (newSkini.OmadarxisId == null || newSkini.OmadarxisId < 0))
        {
            // _logger.LogWarning("Skini has no Omadarxis");
            return Result.Fail("Skini has no Omadarxis");
        }

        childDto.HouseName = newSkini.Name;
        var child = _mapper.Map<Child>(childDto);
        if (child == null)
            return Result.Fail("Failed to map childDto to Child");
        child.SkiniId = newSkini.Id;

        var result = await _childRepository.UpdateChildInDb(id, child);
        if (!result)
            return Result.Fail("Failed to update Child");        
        return Result.Ok();
    }
}