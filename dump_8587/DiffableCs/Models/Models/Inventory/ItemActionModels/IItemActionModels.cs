namespace Models.Inventory.ItemActionModels;

public interface IItemActionModels
{

	public bool TryBuildModel(BattleCharacterModel model, InventorySlotDescription slot, out IItemActionModel itemActionModel) { }

	public bool TryBuildModel(BattleCharacterModel model, EquipSlotDescription slot, out IItemActionModel itemActionModel) { }

	public bool TryBuildModel(BattleCharacterModel model, PocketSlotDescription slot, out IItemActionModel itemActionModel) { }

	public bool TryBuildModel(IInventoryModel inventoryModel, InventorySlotDescription slot, bool isTakeOnly, Func<InventoryItemDescription, Boolean> isItemAllowedFunc, out IItemActionModel itemActionModel) { }

}

