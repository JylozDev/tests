namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class NitroCarUpgradeDescriptions
{
	private static readonly Enum<NitroCarUpgradeDescription> _enum; //Field offset: 0x0

	public static ReadOnlyEnum<NitroCarUpgradeDescription> Enum
	{
		 get { } //Length: 78
	}

	private static NitroCarUpgradeDescriptions() { }

	public static ReadOnlyEnum<NitroCarUpgradeDescription> get_Enum() { }

	private static NitroCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc) { }

}

