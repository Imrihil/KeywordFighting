namespace KeywordFighting;
public interface IEngine
{
    bool IsFinished { get; }
    string? LastAction { get; }
    string? NextAction { get; }
    string[] AvailableActions { get; }
    Task DoActionAsync(int index, CancellationToken cancellationToken);
}

public interface IGameSetupEngine : IEngine;

public interface IGameEngine : IEngine
{
    bool IsWon { get; }
}