namespace KeywordFighting.Model;

public record EquipmentCard(int Power, int Cost) : Card;

public record ArmorCard(int Power, int Cost) : EquipmentCard(Power, Cost);

public record WeaponCard(int Power, int Cost) : EquipmentCard(Power, Cost);
