namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class HornCarUpgradeDescriptions
{
	private static readonly Enum<HornCarUpgradeDescription> _enum; //Field offset: 0x0

	public static ReadOnlyEnum<HornCarUpgradeDescription> Enum
	{
		 get { } //Length: 78
	}

	private static HornCarUpgradeDescriptions() { }

	public static ReadOnlyEnum<HornCarUpgradeDescription> get_Enum() { }

	private static HornCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc) { }

}

