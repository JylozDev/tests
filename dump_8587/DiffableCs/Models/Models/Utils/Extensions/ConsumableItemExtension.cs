namespace Models.Utils.Extensions;

[Extension]
public static class ConsumableItemExtension
{

	[Extension]
	public static bool CanUseConsumableItem(BattleCharacterModel battleCharacter, BattleModeDescription battleMode) { }

	[Extension]
	public static bool CanUseConsumableItemByState(BattleCharacterModel battleCharacter) { }

	[Extension]
	public static bool ContainsConsumableItem(IInventorySlotModel inventorySlotModel) { }

}

