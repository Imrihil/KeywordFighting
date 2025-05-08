using KeywordFighting.Model;

namespace KeywordFighting;
public interface IKeywordFightingContextProvider
{
    KeywordFightingContext Get();
}