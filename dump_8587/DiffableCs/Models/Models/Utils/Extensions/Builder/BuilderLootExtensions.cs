namespace Models.Utils.Extensions.Builder;

[Extension]
public static class BuilderLootExtensions
{

	public static void ClearInventories(BuilderLootEntityInventoryModel model) { }

	[Extension]
	public static IPositionModel CreateInteractPositionModel(BuilderLootDescription description, IPositionModel basePositionModel) { }

	public static int GetBuilderLootCargoInventorySlotEntityId(BuilderLootEntityInventoryModel builderLootEntityInventoryModel, CargoInventoryModel cargoInventoryModel, CargoInventorySlotDescription slotDescription) { }

	public static int GetBuilderLootInventoryPageEntityId(BuilderLootEntityInventoryModel builderLootEntityInventoryModel, IInventoryModel inventoryModel) { }

}

