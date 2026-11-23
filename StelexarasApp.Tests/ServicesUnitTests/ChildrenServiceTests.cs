using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Moq;
using StelexarasApp.Library.Dtos.People;
using StelexarasApp.Library.QueryParameters.People;

namespace StelexarasApp.Tests.ServicesUnitTests;

public class ChildrenServiceTests
{
    private readonly Mock<IChildRepository> _mockChildRepository;
    private readonly ChildrenService _childService;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILoggerFactory> _loggerFactory;
    private readonly Mock<IValidator<ChildDtoBase>> _childValidatorMock;

    public ChildrenServiceTests()
    {
        _loggerFactory = new Mock<ILoggerFactory>();
        _mockChildRepository = new Mock<IChildRepository>();
        _mockMapper = new Mock<IMapper>();
        _childValidatorMock = new Mock<IValidator<ChildDtoBase>>();
        _childService = new ChildrenService(_mockChildRepository.Object, _mockMapper.Object, _loggerFactory.Object.CreateLogger<ChildrenService>(), _childValidatorMock.Object);

        _mockMapper.Setup(m => m.Map<Ekpaideuomenos>(It.IsAny<ChildDtoBase>()))
          .Returns((ChildDtoBase dto) => new Ekpaideuomenos
          {
              LastName = dto.LastName,
              FirstName = dto.FirstName,
              Sex = dto.Sex,
              Age = dto.Age,
              ChildType = dto.ChildType
          });

        _childService = new ChildrenService(
            _mockChildRepository.Object,
            _mockMapper.Object,
            _loggerFactory.Object.CreateLogger<ChildrenService>(),
            _childValidatorMock.Object);

    }

    #region Create    
    [Fact]
    public async Task AddEkpaideuomenos_ShouldReturnTrue_WhenSuccessful()
    {
        // Arrange
        var childDto = new CreateChildRequest { LastName = "Doe", FirstName = "John", Age = 16, ChildType = ChildType.Ekpaideuomenos, HouseName = "Skini1", ParentTel = "1234567890", IsOnLeave = false, Sex = Sex.Male };
        var child = new Ekpaideuomenos { Id = 1, LastName = "Doe", FirstName = "John", Age = 16, ChildType = ChildType.Ekpaideuomenos, Sex = Sex.Male, IsOnLeave = false, ParentId = 1, SkiniId = 1 };

        _mockMapper.Setup(m => m.Map<Child>(childDto)).Returns(child);
        _mockChildRepository.Setup(repo => repo.AddChildInSkini(child, "Skini1")).ReturnsAsync(true);
        _childValidatorMock.Setup(v => v.ValidateAsync(childDto, It.IsAny<CancellationToken>())).ReturnsAsync(new FluentValidation.Results.ValidationResult());

        // Act
        var result = await _childService.CreateChildInService(childDto);

        // Assert
        Assert.True(result.IsSuccess);
        _mockChildRepository.Verify(repo => repo.AddChildInSkini(child, "Skini1"), Times.Once);
    }

    [Fact]
    public async Task CreateChild_ShouldFail_WhenValidationFails()
    {
        // Arrange
        var newChildRequest = new CreateChildRequest { LastName = string.Empty, FirstName = "John", Age = 16, ChildType = ChildType.Ekpaideuomenos, HouseName = "Skini1", ParentTel = "1234567890", IsOnLeave = false, Sex = Sex.Male };

        _childValidatorMock.Setup(v => v.ValidateAsync(newChildRequest, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult(
            [new ValidationFailure("LastName", "childDto last Name is required")]));

        // Act
        var result = await _childService.CreateChildInService(newChildRequest);

        // Assert
        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(repo => repo.AddChildInSkini(It.IsAny<Child>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CreateChild_ShouldFail_WhenRepositoryReturnsFalse()
    {
        // Arrange
        var newChildRequest = new CreateChildRequest
        {
            LastName = "Dae",
            FirstName = "John",
            Age = 16,
            ChildType = ChildType.Ekpaideuomenos,
            ParentTel = "1234567890",
            IsOnLeave = false,
            Sex = Sex.Male,
            HouseName = "Skini1",
        };

        _childValidatorMock.Setup(v => v.ValidateAsync(It.IsAny<CreateChildRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());
        _mockChildRepository.Setup(repo => repo.AddChildInSkini(It.IsAny<Child>(), It.IsAny<string>())).ReturnsAsync(false);

        // Act
        var result = await _childService.CreateChildInService(newChildRequest);

        // Assert
        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(repo => repo.AddChildInSkini(It.IsAny<Child>(), It.IsAny<string>()), Times.Once);
    }
    #endregion

    #region Get
    [Fact]
    public async Task GetEkpaideuomenous_ShouldReturnThem()
    {
        // Arrange
        var expectedChildren = new List<Child>
        {
            new Ekpaideuomenos { Id = 1, LastName = "Doe", FirstName = "Georg", Sex = Sex.Male, Age = 16, ChildType = ChildType.Ekpaideuomenos, ParentId = 1, IsOnLeave = false, SkiniId = 1 },
            new Ekpaideuomenos { Id = 2, LastName = "Smith", FirstName = "Georg",Sex = Sex.Female, Age = 16, ChildType = ChildType.Ekpaideuomenos, ParentId = 2, IsOnLeave = true, SkiniId = 2 }
        };

        _mockChildRepository
            .Setup(repo => repo.GetChildrenInSxoliFromDb(It.IsAny<ChildQueryParameters>()))
            .ReturnsAsync(expectedChildren);

        _mockMapper.Setup(m => m.Map<IEnumerable<ChildResponse>>(It.IsAny<IEnumerable<Child>>()))
                   .Returns((IEnumerable<Child> children) => children.Select(p => new ChildResponse
                   {
                       Id = p.Id,
                       FirstName = p.FirstName,
                       LastName = p.LastName,
                       IsOnLeave = p.IsOnLeave,
                       ParentTel = p.Parent?.Phone ?? string.Empty,
                       HouseName = p.Skini?.Name,
                       Sex = p.Sex,
                       Age = p.Age,
                       ChildType = p.ChildType
                   }));

        // Act
        var result = await _childService.GetChildrenBySxoliInService(new ChildQueryParameters());

        // Assert
        Assert.Equal(2, result.Count());
        foreach (var child in result)
        {
            Assert.Equal(ChildType.Ekpaideuomenos, child.ChildType);
        }
    }

    [Fact]
    public async Task GetChildById_ShouldReturn()
    {
        // Arrange
        var expectedChild = new Child
        {
            Id = 192,
            LastName = "Doe",
            FirstName = "John",
            Age = 30,
            ChildType = ChildType.Kataskinotis,
        };

        _mockChildRepository.Setup(repo => repo.GetChildByIdFromDb(expectedChild.Id, It.IsAny<ChildQueryParameters>()))
                            .ReturnsAsync(expectedChild);
        _mockMapper.Setup(m => m.Map<ChildResponse>(It.IsAny<Child>()))
                   .Returns((Child p) => new ChildResponse
                   {
                       Id = p.Id,
                       LastName = p.LastName,
                       FirstName = p.FirstName,
                       Sex = p.Sex,
                       Age = p.Age,
                       ChildType = p.ChildType
                   });

        // Act
        var result = await _childService.GetChildByIdInService(expectedChild.Id, new ChildQueryParameters());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedChild?.Id, result.Value.Id);
        Assert.Equal(expectedChild?.LastName, result.Value.LastName);
        Assert.Equal(expectedChild?.FirstName, result.Value.FirstName);
        Assert.Equal(expectedChild?.Sex, result.Value.Sex);
        Assert.Equal(expectedChild?.Age, result.Value.Age);
        Assert.Equal(expectedChild?.ChildType, result.Value.ChildType);
    }

    [Fact]
    public async Task GetChildById_ShouldFail_WhenNotFound()
    {
        // Arrange
        int childId = 129;

        _mockChildRepository.Setup(repo => repo.GetChildByIdFromDb(childId, It.IsAny<ChildQueryParameters>()))
                            .ReturnsAsync((Child?)null);

        // Act
        var result = await _childService.GetChildByIdInService(childId, new ChildQueryParameters());

        // Assert
        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(repo => repo.GetChildByIdFromDb(childId, It.IsAny<ChildQueryParameters>()), Times.Once);
    }
    #endregion

    #region Update
    [Fact]
    public async Task UpdateChild_ShouldFail_WhenRepositoryReturnsFalse()
    {
        // Arrange
        var childRequest = new UpdateChildRequest
        {
            LastName = "UpdatedLastName",
            FirstName = "UpdatedFirstName",
            Age = 10,
            IsOnLeave = true,
            Sex = Sex.Male,
            ChildType = ChildType.Ekpaideuomenos,
            ParentTel = "1234567890",
            HouseName = "Skini1"
        };

        var skini = new Skini { Id = 1, Name = "Skini1", Sex = Sex.Male };

        var mappedChild = new Child
        {
            FirstName = childRequest.FirstName,
            LastName = childRequest.LastName,
            IsOnLeave = childRequest.IsOnLeave,
            Age = childRequest.Age,
            ChildType = childRequest.ChildType,
            ParentId = 11, // Fix it to: childRequest.Parent.Id,
            Id = 1, 
            Skini = skini,
            SkiniId = skini.Id,
            Parent = new Parent { Id = 11, Phone = childRequest.ParentTel },
            Sex = childRequest.Sex
        };
                
        _mockChildRepository.Setup(v => v.GetChildByIdFromDb(mappedChild.Id, It.IsAny<ChildQueryParameters>())).ReturnsAsync(mappedChild);
        _mockChildRepository.Setup(v => v.GetChildSkiniByNameFromDb(skini.Name)).ReturnsAsync(skini);

        _mockChildRepository.Setup(repo => repo.UpdateChildInDb(mappedChild.Id, mappedChild)).ReturnsAsync(false);

        _childValidatorMock.Setup(v => v.ValidateAsync(childRequest, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());        
        _mockMapper.Setup(m => m.Map<Child>(childRequest)).Returns(mappedChild);        

        // Act
        var result = await _childService.UpdateChildInService(mappedChild.Id, childRequest);

        // Assert
        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(repo => repo.UpdateChildInDb(mappedChild.Id, mappedChild), Times.Never);
    }

    [Fact]
    public async Task UpdateChild_ShouldFail_WhenChildNotFound()
    {
        // Arrange
        var childRequest = new UpdateChildRequest
        {
            LastName = "UpdatedLastName",
            FirstName = "UpdatedFirstName",
            Age = 10,
            Sex = Sex.Male,
            ChildType = ChildType.Ekpaideuomenos,
            ParentTel = "1234567890",
            HouseName = "Skini1"
        };

        _childValidatorMock.Setup(v => v.ValidateAsync(childRequest, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());
        _mockChildRepository.Setup(r => r.GetChildByIdFromDb(1, It.IsAny<ChildQueryParameters>())).ReturnsAsync((Child)null!);

        // Act
        var result = await _childService.UpdateChildInService(1, childRequest);

        // Assert
        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(r => r.UpdateChildInDb(It.IsAny<int>(), It.IsAny<Child>()), Times.Never);
    }

    [Fact]
    public async Task UpdateChild_ShouldFail_WhenNewSkiniNotFound()
    {
        // Arrange
        var childRequest = new UpdateChildRequest
        {
            LastName = "UpdatedLastName",
            FirstName = "UpdatedFirstName",
            Age = 10,
            Sex = Sex.Male,
            ChildType = ChildType.Ekpaideuomenos,
            ParentTel = "1234567890",
            HouseName = "NoSuchSkini"
        };

        var skini = new Skini { Id = 1, Name = "Skini1", Sex = Sex.Male };
        var childInDb = new Child { Id = 1, Sex = Sex.Male, SkiniId = skini.Id, Skini = skini };

        _childValidatorMock.Setup(v => v.ValidateAsync(childRequest, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());
        _mockChildRepository.Setup(r => r.GetChildByIdFromDb(1, It.IsAny<ChildQueryParameters>())).ReturnsAsync(childInDb);
        _mockChildRepository.Setup(r => r.GetChildSkiniByNameFromDb("NoSuchSkini")).ReturnsAsync((Skini)null!);

        // Act
        var result = await _childService.UpdateChildInService(1, childRequest);

        // Assert
        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(r => r.UpdateChildInDb(It.IsAny<int>(), It.IsAny<Child>()), Times.Never);
    }

    [Fact]
    public async Task UpdateChild_ShouldFail_WhenNewSkiniHasDifferentSex()
    {
        // Arrange
        var childRequest = new UpdateChildRequest
        {
            LastName = "UpdatedLastName",
            FirstName = "UpdatedFirstName",
            Age = 10,
            Sex = Sex.Male,
            ChildType = ChildType.Ekpaideuomenos,
            ParentTel = "1234567890",
            HouseName = "GirlsSkini"
        };

        var oldSkini = new Skini { Id = 1, Name = "Skini1", Sex = Sex.Male };
        var girlsSkini = new Skini { Id = 2, Name = "GirlsSkini", Sex = Sex.Female };
        var childInDb = new Child { Id = 1, Sex = Sex.Male, SkiniId = oldSkini.Id, Skini = oldSkini };

        _childValidatorMock.Setup(v => v.ValidateAsync(childRequest, It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());
        _mockChildRepository.Setup(r => r.GetChildByIdFromDb(1, It.IsAny<ChildQueryParameters>())).ReturnsAsync(childInDb);
        _mockChildRepository.Setup(r => r.GetChildSkiniByNameFromDb("GirlsSkini")).ReturnsAsync(girlsSkini);

        // Act
        var result = await _childService.UpdateChildInService(1, childRequest);

        // Assert
        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(r => r.UpdateChildInDb(It.IsAny<int>(), It.IsAny<Child>()), Times.Never);
    }

    [Fact]
    public async Task UpdateChild_ShouldFail_WhenValidationFails()
    {
        var UpdateChildRequest = new UpdateChildRequest()
        {
            LastName = "UpdateddLastName",
            FirstName = "UpdateddFirstName",
            Age = 10,
            IsOnLeave = true,
            Sex = Sex.Male,
            ChildType = ChildType.Ekpaideuomenos,
            ParentTel = "1234567890",
            HouseName = "Skini11"
        };

        _childValidatorMock.Setup(v => v.ValidateAsync(UpdateChildRequest, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(new ValidationResult([new ValidationFailure("LastName", "LastName is required")]));


        // Act
        var result = await _childService.UpdateChildInService(1, UpdateChildRequest);

        // Assert
        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(repo => repo.UpdateChildInDb(It.IsAny<int>(), It.IsAny<Child>()), Times.Never);
    }
    #endregion

    #region Delete
    [Fact]
    public async Task DeleteChildShouldReturnOk()
    {
        var childToDelete = new Child
        {
            Id = 1,
            LastName = "Deoe",
            FirstName = "Joohn",
            ParentId = 1,
            IsOnLeave = false,
            SkiniId = 1,
            Sex = Sex.Female,
            Age = 30,
            ChildType = ChildType.Ekpaideuomenos
        };

        _mockChildRepository.Setup(repo => repo.GetChildByIdFromDb(childToDelete.Id, It.IsAny<ChildQueryParameters>())).ReturnsAsync(childToDelete);
        _mockChildRepository.Setup(repo => repo.DeleteChildInDb(childToDelete.Id)).ReturnsAsync(true);

        var result = await _childService.DeleteChildInService(childToDelete.Id);

        Assert.True(result.IsSuccess);
        _mockChildRepository.Verify(repo => repo.GetChildByIdFromDb(childToDelete.Id, It.IsAny<ChildQueryParameters>()), Times.Once);
        _mockChildRepository.Verify(repo => repo.DeleteChildInDb(childToDelete.Id), Times.Once);
    }

    [Fact]
    public async Task DeleteChild_ShouldFail_WhenNotFound()
    {
        var childToDelete = new Child
        {
            Id = 1,
            LastName = "Deoe",
            FirstName = "Joohn",
            ParentId = 1,
            IsOnLeave = false,
            SkiniId = 1,
            Sex = Sex.Female,
            Age = 30,
            ChildType = ChildType.Ekpaideuomenos
        };

        _mockChildRepository.Setup(repo => repo.GetChildByIdFromDb(childToDelete.Id, It.IsAny<ChildQueryParameters>())).ReturnsAsync((Child?)null);
        _mockChildRepository.Setup(repo => repo.DeleteChildInDb(childToDelete.Id)).ReturnsAsync(false);

        var result = await _childService.DeleteChildInService(childToDelete.Id);

        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(repo => repo.GetChildByIdFromDb(childToDelete.Id, It.IsAny<ChildQueryParameters>()), Times.Once);
        _mockChildRepository.Verify(repo => repo.DeleteChildInDb(childToDelete.Id), Times.Never);
    }

    [Fact]
    public async Task DeleteChild_ShouldFail_WhenRepositoryReturnsFalse()
    {
        var childToDelete = new Child
        {
            Id = 1,
            LastName = "Deoe",
            FirstName = "Joohn",
            ParentId = 1,
            IsOnLeave = false,
            SkiniId = 1,
            Sex = Sex.Female,
            Age = 30,
            ChildType = ChildType.Ekpaideuomenos
        };

        _mockChildRepository.Setup(repo => repo.GetChildByIdFromDb(childToDelete.Id, It.IsAny<ChildQueryParameters>())).ReturnsAsync(childToDelete);
        _mockChildRepository.Setup(repo => repo.DeleteChildInDb(childToDelete.Id)).ReturnsAsync(false);

        var result = await _childService.DeleteChildInService(childToDelete.Id);

        Assert.True(result.IsFailed);
        _mockChildRepository.Verify(repo => repo.GetChildByIdFromDb(childToDelete.Id, It.IsAny<ChildQueryParameters>()), Times.Once);
        _mockChildRepository.Verify(repo => repo.DeleteChildInDb(childToDelete.Id), Times.Once);
    }
    #endregion
}
