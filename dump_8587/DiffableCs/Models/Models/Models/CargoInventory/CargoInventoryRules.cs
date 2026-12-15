namespace Models.Models.CargoInventory;

public static class CargoInventoryRules
{

	public static void ClearInventory(CargoInventoryModel cargoInventoryModel) { }

	public static bool IsEmpty(CargoInventoryModel cargoInventoryModel) { }

	public static int MoveCargoInventoryItems(CargoInventoryModel fromInventory, CargoInventoryModel toInventory) { }

	public static bool TryGetSlotWithCargo(CargoInventoryModel cargoInventoryModel, CargoDescription cargoDescription, out CargoInventorySlotModel slotModel) { }

}

