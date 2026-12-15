namespace Models.References.Car.Upgrades;

[Extension]
public static class EcuCarUpgradeDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadEcuCarUpgradeDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out EcuCarUpgradeDescription value0) { }

	[Extension]
	public static void WriteEcuCarUpgradeDescription(IBinaryWriteStream stream0, EcuCarUpgradeDescription value) { }

}

