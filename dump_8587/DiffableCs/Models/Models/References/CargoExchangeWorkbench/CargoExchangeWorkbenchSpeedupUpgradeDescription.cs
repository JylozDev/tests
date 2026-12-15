namespace Models.References.CargoExchangeWorkbench;

[BinarySerializable]
public class CargoExchangeWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <SpeedupPercent>k__BackingField; //Field offset: 0x28

	public InventoryItemDescription InventoryItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SpeedupPercent
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CargoExchangeWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, float speedupPercent) { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	[CompilerGenerated]
	public float get_SpeedupPercent() { }

}

