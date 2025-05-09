namespace KeywordFighting.Model;
public abstract record WoundCard(double Value) : Card;
public record LightWoundCard() : WoundCard(0.75);
public record SeriousWoundCard() : WoundCard(1);
public record StunCard() : WoundCard(0.6);