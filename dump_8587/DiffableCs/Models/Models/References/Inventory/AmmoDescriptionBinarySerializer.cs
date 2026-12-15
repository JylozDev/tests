namespace Models.References.Inventory;

[Extension]
public static class AmmoDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadAmmoDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemSellPriceModifier> InventoryItemSellPriceModifierEnum, out AmmoDescription value0) { }

	[Extension]
	public static void WriteAmmoDescription(IBinaryWriteStream stream0, AmmoDescription value) { }

}

