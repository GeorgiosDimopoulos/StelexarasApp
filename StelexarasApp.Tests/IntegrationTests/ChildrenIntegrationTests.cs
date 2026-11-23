using Microsoft.Extensions.Logging.Abstractions;

namespace StelexarasApp.Tests.IntegrationTests;

[Collection(DatabaseCollection.Name)]
public class ChildrenIntegrationTests : IDisposable
{
    private readonly AppDbContext _dbContext;    
    private readonly ChildRepository _repository;

    public ChildrenIntegrationTests(DatabaseFixture fixture)
    {
        _dbContext = new AppDbContext(fixture.Options);
        _repository = new ChildRepository(_dbContext, NullLoggerFactory.Instance);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }
}

