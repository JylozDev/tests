namespace Models.References.LootObject;

[Extension]
public static class LootObjectItemDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadLootObjectItemDescription(IBinaryReadStream stream0, ReadOnlyEnum<AchievementDescription> AchievementDescriptionEnum, ReadOnlyEnum<GrandHeistDescription> GrandHeistDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<LootObjectCollidersDescription> LootObjectCollidersDescriptionEnum, out LootObjectItemDescription value0) { }

	[Extension]
	public static void WriteLootObjectItemDescription(IBinaryWriteStream stream0, LootObjectItemDescription value) { }

}

