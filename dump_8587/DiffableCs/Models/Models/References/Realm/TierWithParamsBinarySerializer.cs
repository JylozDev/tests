namespace Models.References.Realm;

[Extension]
public static class TierWithParamsBinarySerializer
{

	[Extension]
	public static bool TryReadTierWithParams(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out TierWithParams value0) { }

	[Extension]
	public static void WriteTierWithParams(IBinaryWriteStream stream0, TierWithParams value) { }

}

