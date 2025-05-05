namespace KeywordFighting.Model;

public abstract record WoundCard : Card;

public record LightWoundCard : WoundCard;

public record SeriousWoundCard : WoundCard;

public record StunCard : WoundCard;