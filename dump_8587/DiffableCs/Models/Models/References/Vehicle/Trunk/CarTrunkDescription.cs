namespace Models.References.Vehicle.Trunk;

[BinarySerializable]
public class CarTrunkDescription : VehicleTrunkDescription
{

	public CarTrunkDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryFunc, CargoInventoryDescription cargoInventory, Func<VehicleTrunkInventorySettingsDescription> inventorySettingsFunc) { }

}

