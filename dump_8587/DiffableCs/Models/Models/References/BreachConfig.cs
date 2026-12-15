namespace Models.References;

[BinarySerializable]
public class BreachConfig
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ShelvingBreachItemFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <StorageBreachItemFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <VehicleTrunkBreachItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <BuilderBreachDuration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <RepairDuration>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <VehicleTrunkBreachCastTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly long <VehicleTrunkBreachDuration>k__BackingField; //Field offset: 0x40

	public long BuilderBreachDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long RepairDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription ShelvingBreachItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ShelvingBreachItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription StorageBreachItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> StorageBreachItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long VehicleTrunkBreachCastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long VehicleTrunkBreachDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription VehicleTrunkBreachItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> VehicleTrunkBreachItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreachConfig(Func<InventoryItemDescription> shelvingBreachItemFunc, Func<InventoryItemDescription> storageBreachItemFunc, Func<InventoryItemDescription> vehicleTrunkBreachItemFunc, long builderBreachDuration, long repairDuration, long vehicleTrunkBreachCastTime, long vehicleTrunkBreachDuration) { }

	[CompilerGenerated]
	public long get_BuilderBreachDuration() { }

	[CompilerGenerated]
	public long get_RepairDuration() { }

	public InventoryItemDescription get_ShelvingBreachItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ShelvingBreachItemFunc() { }

	public InventoryItemDescription get_StorageBreachItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_StorageBreachItemFunc() { }

	[CompilerGenerated]
	public long get_VehicleTrunkBreachCastTime() { }

	[CompilerGenerated]
	public long get_VehicleTrunkBreachDuration() { }

	public InventoryItemDescription get_VehicleTrunkBreachItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_VehicleTrunkBreachItemFunc() { }

}

