namespace Models.References.Car.Upgrades;

[BinarySerializable]
public class EcuCarUpgradeDescription : CarUpgradeDescription
{

	public EcuCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc) { }

}

