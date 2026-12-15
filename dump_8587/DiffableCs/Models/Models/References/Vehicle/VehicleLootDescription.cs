namespace Models.References.Vehicle;

public static class VehicleLootDescription
{
	public const int MaxCount = 50; //Field offset: 0x0
	public const long LootRemoveDelay = 300000; //Field offset: 0x0

	public static InteractDescription InteractDescription
	{
		 get { } //Length: 137
	}

	public static Vector3 InteractPosition
	{
		 get { } //Length: 145
	}

	public static InteractDescription get_InteractDescription() { }

	public static Vector3 get_InteractPosition() { }

	public static int GetVehicleLootInventoryCargoInventorySlotEntityId(VehicleLootEntityInventoryModel lootInventoryModel, CargoInventorySlotDescription slotDescription) { }

	public static int GetVehicleLootInventoryCargoInventorySlotEntityId(int lootInventoryEntityId, CargoInventorySlotDescription slotDescription) { }

}

