namespace Models.References.Cargo;

[Extension]
public static class ChargedCargoCollectRewardDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadChargedCargoCollectRewardDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out ChargedCargoCollectRewardDescription value0) { }

	[Extension]
	public static void WriteChargedCargoCollectRewardDescription(IBinaryWriteStream stream0, ChargedCargoCollectRewardDescription value) { }

}

