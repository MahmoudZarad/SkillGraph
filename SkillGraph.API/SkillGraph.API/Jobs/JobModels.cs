namespace SkillGraph.API.Jobs
{
    public sealed class JobRecommendation
    {
        public string JobTitle { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public int MatchedSkills { get; set; }
    }

    public sealed class SkillGap
    {
        public string JobTitle { get; set; } = string.Empty;
        public List<string> MatchedSkills { get; set; } = [];
        public List<string> MissingSkills { get; set; } = [];
    }
}
