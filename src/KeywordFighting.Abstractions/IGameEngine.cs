namespace KeywordFighting
{
    public interface IGameEngine
    {
        public bool IsFinished { get; }
        public Task<string> ContinueAsync(string? action, CancellationToken cancellationToken);
    }
}
