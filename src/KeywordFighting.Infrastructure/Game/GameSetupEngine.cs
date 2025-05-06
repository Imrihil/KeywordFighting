namespace KeywordFighting.Game;

class GameSetupEngine : IGameSetupEngine
{
    public bool IsFinished { get; } = true;
    public async Task<ActionResult> ContinueAsync(string? action, CancellationToken cancellationToken)
    {
        return new ActionResult(false, null);
    }
}