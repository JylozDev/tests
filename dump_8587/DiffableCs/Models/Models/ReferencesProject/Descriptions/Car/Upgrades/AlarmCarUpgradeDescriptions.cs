namespace Models.ReferencesProject.Descriptions.Car.Upgrades;

public static class AlarmCarUpgradeDescriptions
{
	private static readonly Enum<AlarmCarUpgradeDescription> _enum; //Field offset: 0x0

	public static ReadOnlyEnum<AlarmCarUpgradeDescription> Enum
	{
		 get { } //Length: 78
	}

	private static AlarmCarUpgradeDescriptions() { }

	public static ReadOnlyEnum<AlarmCarUpgradeDescription> get_Enum() { }

	private static AlarmCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc) { }

}

