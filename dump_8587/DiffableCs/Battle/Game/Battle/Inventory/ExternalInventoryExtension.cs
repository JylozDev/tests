namespace Game.Battle.Inventory;

public static class ExternalInventoryExtension
{
	private static readonly Func<InventoryItemDescription, Boolean> _defaultAllowed; //Field offset: 0x0

	private static ExternalInventoryExtension() { }

	public static bool DefaultIsItemAllowed(InventoryItemDescription itemDescription) { }

	public static Func<InventoryItemDescription, Boolean> GetIsItemAllowedFunc(WorldEntitiesModel worldEntitiesModel, ExternalItemMoveContext context) { }

	public static Func<InventoryItemDescription, Boolean> GetIsItemAllowedFunc(WorldEntitiesModel worldEntitiesModel, CurrentInventoryModel inventoryModel) { }

	private static Func<InventoryItemDescription, Boolean> GetIsItemAllowedFunc(WorldEntitiesModel worldEntitiesModel, int entityId) { }

}

