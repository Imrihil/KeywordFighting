namespace KeywordFighting;

public interface IGameEngine
{
    bool IsFinished { get; }
    bool IsWon { get; set; }
    Task<ActionResult> ContinueAsync(string? action, CancellationToken cancellationToken);
}

public record ActionResult(bool IsSuccess, string? Description);