namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <SpeedupPercent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> <SlotTypeFunc>k__BackingField; //Field offset: 0x30

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription SlotType
	{
		 get { } //Length: 37
	}

	public Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> SlotTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SpeedupPercent
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CargoOpenWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> slotTypeFunc, float speedupPercent) { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	public CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription get_SlotType() { }

	[CompilerGenerated]
	public Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> get_SlotTypeFunc() { }

	[CompilerGenerated]
	public float get_SpeedupPercent() { }

	public InventoryItemDescription GetItem() { }

}

