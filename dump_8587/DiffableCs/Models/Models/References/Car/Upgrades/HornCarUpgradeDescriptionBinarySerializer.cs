namespace Models.References.Car.Upgrades;

[Extension]
public static class HornCarUpgradeDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadHornCarUpgradeDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out HornCarUpgradeDescription value0) { }

	[Extension]
	public static void WriteHornCarUpgradeDescription(IBinaryWriteStream stream0, HornCarUpgradeDescription value) { }

}

