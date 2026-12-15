namespace Models.References.Car.Upgrades;

public interface ICarUpgradeDescription
{

	public CarUpgradesHolderTypeDescription HolderType
	{
		 get { } //Length: 0
	}

	public InventoryItemDescription Item
	{
		 get { } //Length: 0
	}

	public CarUpgradesHolderTypeDescription get_HolderType() { }

	public InventoryItemDescription get_Item() { }

}

