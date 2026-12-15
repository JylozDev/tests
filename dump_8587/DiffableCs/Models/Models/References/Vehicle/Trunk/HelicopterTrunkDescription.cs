namespace Models.References.Vehicle.Trunk;

[BinarySerializable]
public class HelicopterTrunkDescription : VehicleTrunkDescription
{

	public HelicopterTrunkDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryFunc, CargoInventoryDescription cargoInventory, Func<VehicleTrunkInventorySettingsDescription> inventorySettingsFunc) { }

}

