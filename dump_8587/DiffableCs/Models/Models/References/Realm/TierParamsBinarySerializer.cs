namespace Models.References.Realm;

[Extension]
public static class TierParamsBinarySerializer
{

	[Extension]
	public static bool TryReadTierParams(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum, out TierParams value0) { }

	[Extension]
	public static void WriteTierParams(IBinaryWriteStream stream0, TierParams value) { }

}

