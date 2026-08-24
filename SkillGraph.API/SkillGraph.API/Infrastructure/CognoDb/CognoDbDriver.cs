using Microsoft.Extensions.Options;
using Neo4j.Driver;
using SkillGraph.API.Configuration;

namespace SkillGraph.API.Infrastructure.CognoDb;

public sealed class CognoDbDriver : IAsyncDisposable
{
    private readonly IDriver _driver;

    public CognoDbDriver(IOptions<CognoDbOptions> options)
    {
        var settings = options.Value;

        _driver = GraphDatabase.Driver(
            settings.Uri,
            AuthTokens.Basic(
                settings.Username,
                settings.Password));
    }

    public IAsyncSession AsyncSession()
        => _driver.AsyncSession();

    public async ValueTask DisposeAsync()
    {
        await _driver.DisposeAsync();
    }
}