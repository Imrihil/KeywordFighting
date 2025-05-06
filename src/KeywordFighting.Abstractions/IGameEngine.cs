namespace KeywordFighting;

public interface IEngine
{
    bool IsFinished { get; }
    Task<ActionResult> ContinueAsync(string? action, CancellationToken cancellationToken);
}

public interface IGameSetupEngine : IEngine;

public interface IGameEngine : IEngine
{
    bool IsWon { get; set; }
}

public record ActionResult(bool IsSuccess, string? Description);