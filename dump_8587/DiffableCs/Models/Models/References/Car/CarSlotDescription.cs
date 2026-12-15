namespace Models.References.Car;

[BinarySerializable]
public class CarSlotDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CarDescription> <DefaultCarFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<CarTrunkDescription> <TrunkFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <HasUpgradeSlots>k__BackingField; //Field offset: 0x38

	public CarDescription DefaultCar
	{
		 get { } //Length: 37
	}

	public Func<CarDescription> DefaultCarFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasTrunk
	{
		 get { } //Length: 49
	}

	public bool HasUpgradeSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public CarTrunkDescription Trunk
	{
		 get { } //Length: 37
	}

	public Func<CarTrunkDescription> TrunkFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarSlotDescription(string id, int index, Func<CarDescription> defaultCarFunc, Func<InventoryItemDescription> inventoryItemFunc, Func<CarTrunkDescription> trunkFunc, bool hasUpgradeSlots) { }

	public CarDescription get_DefaultCar() { }

	[CompilerGenerated]
	public Func<CarDescription> get_DefaultCarFunc() { }

	public bool get_HasTrunk() { }

	[CompilerGenerated]
	public bool get_HasUpgradeSlots() { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

	public CarTrunkDescription get_Trunk() { }

	[CompilerGenerated]
	public Func<CarTrunkDescription> get_TrunkFunc() { }

}

