namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchSlotPrivateData : CompositeData
{
	[CompilerGenerated]
	private readonly InventoryData <Inventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventoryRevealIdData <InventoryRevealId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DynamicLineCount>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Int32> DynamicLineCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryData Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryRevealIdData InventoryRevealId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchSlotPrivateData() { }

	public CargoOpenWorkbenchSlotPrivateData(CargoOpenWorkbenchSlotDatabaseData slotDatabaseData) { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DynamicLineCount() { }

	[CompilerGenerated]
	public InventoryData get_Inventory() { }

	[CompilerGenerated]
	public InventoryRevealIdData get_InventoryRevealId() { }

}

