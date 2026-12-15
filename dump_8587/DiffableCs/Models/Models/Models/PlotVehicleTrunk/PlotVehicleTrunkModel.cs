namespace Models.Models.PlotVehicleTrunk;

public class PlotVehicleTrunkModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <InventoryAdditionalLines>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventoryModel <Inventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventoryRevealIdModel <InventoryRevealIdModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <CargoInventoryAdditionalSlots>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CargoInventoryModel <CargoInventoryModel>k__BackingField; //Field offset: 0x38

	public IPrimitiveModel<Int32> CargoInventoryAdditionalSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryModel CargoInventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public IInventoryModel Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> InventoryAdditionalLines
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryRevealIdModel InventoryRevealIdModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotVehicleTrunkModel(int id, PlotVehicleTrunkEntityData data) { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_CargoInventoryAdditionalSlots() { }

	[CompilerGenerated]
	public CargoInventoryModel get_CargoInventoryModel() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IInventoryModel get_Inventory() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_InventoryAdditionalLines() { }

	[CompilerGenerated]
	public InventoryRevealIdModel get_InventoryRevealIdModel() { }

}

