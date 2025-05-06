
namespace KeywordFighting.Model;

public class Deck<T>
{
    public int Size => _cards.Count;

    private readonly Queue<T> _cards;

    public readonly List<T> Discarded = new();

    public Deck(IEnumerable<T> enumerable)
    {
        var array = enumerable.ToArray();
        Random.Shared.Shuffle(array);
        _cards = new Queue<T>(array);
    }

    protected IEnumerable<T> Draw(int count)
    {
        while (--count >= 0)
        {
            var item = DrawNext();
            if (item != null)
                yield return item;
        }
    }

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

public class FightCardDeck(IEnumerable<FightCard> records) : Deck<FightCard>(records)
{
    public void Draw(Character character) =>
        character.AddCards(Draw(character.MissingCards));
}