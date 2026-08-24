using Neo4j.Driver;
using SkillGraph.API.Infrastructure.CognoDb;

namespace SkillGraph.API.Jobs;

public sealed class JobService
{
    private readonly CognoDbDriver _database;

    public JobService(CognoDbDriver database)
    {
        _database = database;
    }

    public async Task<IReadOnlyList<JobRecommendation>> GetRecommendationsAsync(
        string personName)
    {
        await using var session = _database.AsyncSession();

        var result = await session.ExecuteReadAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync("""
                MATCH (p:Person {name: $personName})
                      -[:HAS_SKILL]->(s:Skill)
                      -[:REQUIRED_FOR]->(j:Job)
                      -[:AT_COMPANY]->(c:Company)
                WITH j, c, count(DISTINCT s) AS matchedSkills
                RETURN j.title AS jobTitle,
                       c.name AS company,
                       matchedSkills
                ORDER BY matchedSkills DESC
                """,
                new { personName });

            return await cursor.ToListAsync();
        });

        return result.Select(record => new JobRecommendation
        {
            JobTitle = record["jobTitle"].As<string>(),
            Company = record["company"].As<string>(),
            MatchedSkills = record["matchedSkills"].As<int>()
        }).ToList();
    }

    public async Task<SkillGap?> GetSkillGapAsync(
        string personName,
        string jobTitle)
    {
        await using var session = _database.AsyncSession();

        var result = await session.ExecuteReadAsync(async transaction =>
        {
            var cursor = await transaction.RunAsync("""
                MATCH (p:Person {name: $personName})
                MATCH (j:Job {title: $jobTitle})
                MATCH (j)<-[:REQUIRED_FOR]-(required:Skill)
                OPTIONAL MATCH (p)-[:HAS_SKILL]->(owned:Skill)
                WITH j,
                     collect(DISTINCT required.name) AS requiredSkills,
                     collect(DISTINCT owned.name) AS ownedSkills
                RETURN j.title AS jobTitle,
                       requiredSkills,
                       ownedSkills
                """,
                new { personName, jobTitle });

            return await cursor.SingleOrDefaultAsync();
        });

        if (result is null)
            return null;

        var required = result["requiredSkills"]
            .As<List<object>>()
            .Select(x => x.As<string>())
            .ToList();

        var owned = result["ownedSkills"]
            .As<List<object>>()
            .Select(x => x.As<string>())
            .ToHashSet();

        return new SkillGap
        {
            JobTitle = result["jobTitle"].As<string>(),
            MatchedSkills = required.Where(owned.Contains).ToList(),
            MissingSkills = required.Where(x => !owned.Contains(x)).ToList()
        };
    }
}