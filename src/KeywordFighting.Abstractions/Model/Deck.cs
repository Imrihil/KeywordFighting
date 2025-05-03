
namespace KeywordFighting.Model;

public class Deck<T>
{
    public int Size => _cards.Count;

    private readonly List<T> _cards;

    public Deck(IEnumerable<T> records)
    {
        var array = records.ToArray();
        Random.Shared.Shuffle(array);
        _cards = array.ToList();
    }
}