namespace Models.References.BattlePass;

[Extension]
public static class BattlePassFreeRewardDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadBattlePassFreeRewardDescription(IBinaryReadStream stream0, ReadOnlyEnum<BattlePassRandomItemDescription> BattlePassRandomItemDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out BattlePassFreeRewardDescription value0) { }

	[Extension]
	public static void WriteBattlePassFreeRewardDescription(IBinaryWriteStream stream0, BattlePassFreeRewardDescription value) { }

}

