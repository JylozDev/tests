namespace Models.References.CargoExchangeWorkbench;

[BinarySerializable]
public class CargoExchangeWorkbenchAdditionalSlotUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <AdditionalSlots>k__BackingField; //Field offset: 0x28

	public int AdditionalSlots
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InventoryItemDescription InventoryItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchAdditionalSlotUpgradeDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, int additionalSlots) { }

	[CompilerGenerated]
	public int get_AdditionalSlots() { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

}

