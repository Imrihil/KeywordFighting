
namespace KeywordFighting.Model;

public class Deck<T>
{
    public int Size => _cards.Count;

    private readonly Queue<T> _cards;

    protected readonly List<T> Discarded = [];

    public Deck(IEnumerable<T> enumerable)
    {
        var array = enumerable.ToArray();
        Random.Shared.Shuffle(array);
        _cards = new Queue<T>(array);
    }

    public IEnumerable<T> Draw(int count)
    {
        while (--count >= 0)
        {
            var item = DrawNext();
            if (item != null)
                yield return item;
        }
    }

    public void Discard(T card) =>
        Discarded.Add(card);

    private T? DrawNext()
    {
        if (!_cards.Any())
        {
            var array = Discarded.ToArray();
            Random.Shared.Shuffle(array);
            EnqueueMany(array);
            Discarded.Clear();
        }

        _cards.TryDequeue(out var item);
        return item;
    }

    private void EnqueueMany(T[] array)
    {
        foreach (var item in array)
            _cards.Enqueue(item);
    }
}