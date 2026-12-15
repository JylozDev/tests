namespace Game.Battle.Inventory;

public static class CooldownSettings
{
	private const long CooldownInsignificanceThreshold = 1500; //Field offset: 0x0

	public static bool IsCooldownSignificant(UsableItemDescription item) { }

	public static bool IsCooldownSignificant(ThrowableItemDescription item) { }

}

