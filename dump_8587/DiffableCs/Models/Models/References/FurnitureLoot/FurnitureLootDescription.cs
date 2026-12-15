namespace Models.References.FurnitureLoot;

public static class FurnitureLootDescription
{
	public const int MaxCount = 25; //Field offset: 0x0
	public const long Lifetime = 120000; //Field offset: 0x0
	public const int MaxInventoryPagesCount = 16; //Field offset: 0x0
	public const int MaxCargoInventoryPagesCount = 2; //Field offset: 0x0

	public static InteractDescription InteractDescription
	{
		 get { } //Length: 137
	}

	public static Vector3 InteractPosition
	{
		 get { } //Length: 145
	}

	public static CargoInventoryDescription PageCargoInventoryDescription
	{
		 get { } //Length: 80
	}

	public static InventoryCellsSizeDescription PageInventoryDescription
	{
		 get { } //Length: 82
	}

	public static InteractDescription get_InteractDescription() { }

	public static Vector3 get_InteractPosition() { }

	public static CargoInventoryDescription get_PageCargoInventoryDescription() { }

	public static InventoryCellsSizeDescription get_PageInventoryDescription() { }

	public static int GetFurnitureLootCargoInventorySlotEntityId(FurnitureLootEntityInventoryModel furnitureLootEntityInventoryModel, CargoInventoryModel cargoInventoryModel, CargoInventorySlotDescription slotDescription) { }

	public static int GetFurnitureLootInventoryPageEntityId(FurnitureLootEntityInventoryModel furnitureLootEntityInventoryModel, IInventoryModel inventoryModel) { }

}

