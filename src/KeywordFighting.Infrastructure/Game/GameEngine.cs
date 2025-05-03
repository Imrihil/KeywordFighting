namespace KeywordFighting.Game
{
    internal class GameEngine : IGameEngine
    {
        public bool IsFinished { get; private set; }
        public async Task<string> ContinueAsync(string? action, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                IsFinished = true;

            if (action == null)
                return "Initialization!";

            return "Unknown action";
        }
    }
}
