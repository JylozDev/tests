namespace Models.Inventory.ItemActionModels;

public class ItemActionModels : IItemActionModels
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10

	public ItemActionModels(WorldEntitiesModel worldEntitiesModel) { }

	public override bool TryBuildModel(BattleCharacterModel model, InventorySlotDescription slot, out IItemActionModel itemActionModel) { }

	public override bool TryBuildModel(BattleCharacterModel model, EquipSlotDescription slot, out IItemActionModel itemActionModel) { }

	public override bool TryBuildModel(BattleCharacterModel model, PocketSlotDescription slot, out IItemActionModel itemActionModel) { }

	public override bool TryBuildModel(IInventoryModel inventoryModel, InventorySlotDescription slot, bool isTakeOnly, Func<InventoryItemDescription, Boolean> isItemAllowedFunc, out IItemActionModel itemActionModel) { }

}

