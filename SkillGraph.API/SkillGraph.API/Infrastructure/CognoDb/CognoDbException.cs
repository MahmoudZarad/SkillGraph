namespace SkillGraph.API.Infrastructure.CognoDb;

public sealed class CognoDbException : Exception
{
    public CognoDbException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}