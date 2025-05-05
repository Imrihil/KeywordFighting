namespace KeywordFighting;

public interface IGameEngine
{
    public bool IsFinished { get; }
    public bool IsWon { get; set; }
    public Task<ActionResult> ContinueAsync(string? action, CancellationToken cancellationToken);
}

public record ActionResult(bool IsSuccess, string? Description);