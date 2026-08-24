using Microsoft.AspNetCore.Mvc;
using Neo4j.Driver;
using SkillGraph.API.Infrastructure.CognoDb;

namespace SkillGraph.API.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    private readonly CognoDbDriver _database;

    public HealthController(CognoDbDriver database)
    {
        _database = database;
    }

    [HttpGet]
    public async Task<IActionResult> Check()
    {
        await using var session = _database.AsyncSession();

        var result = await session.ExecuteReadAsync(
            async transaction =>
            {
                var cursor = await transaction.RunAsync(
                    "RETURN 1 AS result");

                return await cursor.SingleAsync();
            });

        return Ok(new
        {
            status = "Healthy",
            database = "CognoDB",
            result = result["result"].As<int>()
        });
    }
}