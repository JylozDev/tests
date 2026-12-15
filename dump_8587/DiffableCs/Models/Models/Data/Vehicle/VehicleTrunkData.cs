namespace Models.Data.Vehicle;

public class VehicleTrunkData : CompositeData
{
	[CompilerGenerated]
	private readonly InventoryData <Inventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventoryRevealIdData <InventoryRevealId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoInventoryData <CargoInventory>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <InventoryAdditionalLines>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CargoInventoryAdditionalSlots>k__BackingField; //Field offset: 0x40

	public CargoInventoryData CargoInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> CargoInventoryAdditionalSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryData Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> InventoryAdditionalLines
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryRevealIdData InventoryRevealId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleTrunkData() { }

	[CompilerGenerated]
	public CargoInventoryData get_CargoInventory() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CargoInventoryAdditionalSlots() { }

	[CompilerGenerated]
	public InventoryData get_Inventory() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_InventoryAdditionalLines() { }

	[CompilerGenerated]
	public InventoryRevealIdData get_InventoryRevealId() { }

}

