using Microsoft.AspNetCore.Mvc;

namespace SkillGraph.API.Jobs;

[ApiController]
[Route("api/jobs")]
public sealed class JobsController : ControllerBase
{
    private readonly JobService _jobService;

    public JobsController(JobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet("recommended/{personName}")]
    public async Task<ActionResult<IEnumerable<JobRecommendation>>> GetRecommendations(string personName)
    {
        var result = await _jobService.GetRecommendationsAsync(personName);
        return Ok(result);
    }

    [HttpGet("{jobTitle}/skill-gap/{personName}")]
    public async Task<ActionResult<SkillGap>> GetSkillGap(
        string jobTitle,
        string personName)
    {
        var result =
            await _jobService.GetSkillGapAsync(
                personName,
                jobTitle);

        if (result is null)
            return NotFound();

        return Ok(result);
    }
}