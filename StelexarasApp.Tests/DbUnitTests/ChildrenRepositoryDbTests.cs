using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.DataCollection;

namespace StelexarasApp.Tests.DbUnitTests;

public class ChildrenRepositoryDbTests
{
    private readonly IChildRepository _childRepository;
    private readonly AppDbContext _dbContext;
    private readonly ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

    public ChildrenRepositoryDbTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
           .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
           .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
           .Options;
        _dbContext = new AppDbContext(options);
        _childRepository = new ChildRepository(_dbContext, loggerFactory);
    }

    [Theory]
    [InlineData(ChildType.Kataskinotis)]
    [InlineData(ChildType.Ekpaideuomenos)]
    public async Task AddKataskinotis_ShouldReturnExpectedResult(ChildType ChildType)
    {
        var child = new Child { LastName = "Test ChildL", FirstName = "Test ChildF", Age = 10, ChildType = ChildType, Sex = Sex.Male };
        var omadarxis = new Omadarxis { LastName = "OmadarxisL", FirstName = "OmadarxisF", Age = 20, Sex = Sex.Male };

        var tomeas = GetTomeas("A", new Random().Next(1, 100));
        var koinotita = GetKoinotita(21, "TestKoinotita");
        var skini = new Skini
        {
            Id = 43 + new Random().Next(1, 100),
            Name = "TestSkini",
            Koinotita = koinotita,
            Sex = Sex.Male,
            OmadarxisId = omadarxis.Id,
            KoinotitaId = koinotita.Id
        };
        await _dbContext.Tomeis.AddAsync(tomeas);
        await _dbContext.Koinotites.AddAsync(koinotita);
        await _dbContext.Skines.AddAsync(skini);

        await _dbContext.SaveChangesAsync();
        var result = await _childRepository.AddChildInSkini(child, skini.Name);

        Assert.True(result);

        var addedChild = await _dbContext.Children!.FindAsync(child.Id);
        Assert.NotNull(addedChild);
        Assert.Equal(child.LastName, addedChild.LastName);
        Assert.Equal(child.FirstName, addedChild.FirstName);
        Assert.Equal(child.Age, addedChild.Age);
        Assert.Equal(child.ChildType, addedChild.ChildType);
    }

    [Theory]
    [InlineData(6, ChildType.Kataskinotis, true)]
    [InlineData(7, ChildType.Ekpaideuomenos, true)]
    [InlineData(-1, ChildType.Kataskinotis, false)]
    [InlineData(0, ChildType.Ekpaideuomenos, false)]
    public async Task DeleteChildInDbAsync_ShouldReturnExpectedResult(int id, ChildType ChildType, bool expectedResult)
    {
        // Arrange
        Child child = new() { Id = id, LastName = "Test LName", FirstName = "ChildF", Age = 10, ChildType = ChildType };
        if (id > 0)
        {
            await _dbContext.Children!.AddAsync(child);
            await _dbContext.SaveChangesAsync();
        }

        // Act
        var result = await _childRepository.DeleteChildInDb(id);

        // Assert
        Assert.Equal(expectedResult, result);

        if (expectedResult)
        {
            var deletedChild = await _dbContext.Children!.FindAsync(id);
            Assert.Null(deletedChild);
        }
    }

    [Fact]
    public async Task MoveChildToNewSkini_ShouldWork()
    {
        // Arrange
        var koinotita = new Koinotita
        {
            Id = 100,
            Name = "Ipiros",
            TomeasId = 100,
            Skines = []
        };

        var existingSkini = new Skini
        {
            Id = 400,
            Name = "Pindos",
            Sex = Sex.Male,
            KoinotitaId = koinotita.Id,
            Koinotita = koinotita,
            Children = []
        };

        var newSkini = new Skini
        {
            Id = 123,
            Name = "NewSkini",
            Koinotita = koinotita,
            KoinotitaId = koinotita.Id,
            Sex = Sex.Male,
            Children = new List<Child>()
        };

        var child = new Child
        {
            Id = 456,
            LastName = "ChildL",
            FirstName = "ChildF",
            Age = 15,
            Sex = Sex.Male,
            Skini = existingSkini,
            SkiniId = existingSkini.Id,
            ChildType = ChildType.Kataskinotis,
        };

        await _dbContext.Skines.AddAsync(existingSkini);
        await _dbContext.Skines.AddAsync(newSkini);
        await _dbContext.Children.AddAsync(child);
        await _dbContext.SaveChangesAsync();

        child.Skini = newSkini;
        child.SkiniId = newSkini.Id;
        var result = await _childRepository.UpdateChildInDb(child.Id, child);

        var movedChild = await _dbContext.Children!
                .Include(p => p.Skini)
                .FirstOrDefaultAsync(p => p.Id == child.Id);

        Assert.NotNull(movedChild);
        Assert.Equal(newSkini.Id, movedChild.Skini.Id);
    }

    [Fact]
    public async Task MoveChildToNewSkini_ShouldNotWork_ForDifferentSex()
    {

    }

    [Theory]
    [InlineData(13, "Updated Name", true)]
    [InlineData(21, null, false)]
    public async Task UpdateChildInDb_ShouldReturnExpectedResult(int id, string newName, bool expectedResult)
    {
        // Arrange
        var child = new Child
        {
            Id = id,
            LastName = "New Child",
            Age = 10,
            ChildType = ChildType.Kataskinotis,
            Sex = Sex.Male
        };

        await _dbContext.Children!.AddAsync(child);
        await _dbContext.SaveChangesAsync();

        if (!string.IsNullOrEmpty(newName))
            child.LastName = newName;
        else
            child = null;

        // Act
        var result = await _childRepository.UpdateChildInDb(id, child);

        // Assert
        Assert.Equal(expectedResult, result);
        if (expectedResult)
        {
            var updatedChild = await _dbContext.Children.FindAsync(id);
            Assert.NotNull(updatedChild);
            Assert.Equal(newName, updatedChild.LastName);
        }
    }

    private static Tomeas GetTomeas(string name, int id)
    {
        return new Tomeas
        {
            Name = name,
            Id = id
        };
    }

    private static Koinotita GetKoinotita(int id, string name)
    {
        return new Koinotita
        {
            Id = id,
            Name = name,
            Tomeas = GetTomeas("A", 1)
        };
    }
}
