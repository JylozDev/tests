namespace Models.References.CargoChargeWorkbench;

[BinarySerializable]
public class CargoChargeWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> <SlotTypeFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <SpeedupPercent>k__BackingField; //Field offset: 0x30

	public InventoryItemDescription Item
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription SlotType
	{
		 get { } //Length: 37
	}

	public Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> SlotTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SpeedupPercent
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CargoChargeWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> slotTypeFunc, float speedupPercent) { }

	public InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	public CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription get_SlotType() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> get_SlotTypeFunc() { }

	[CompilerGenerated]
	public float get_SpeedupPercent() { }

}

