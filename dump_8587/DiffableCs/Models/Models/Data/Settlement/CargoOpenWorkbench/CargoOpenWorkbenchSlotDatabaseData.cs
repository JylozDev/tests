namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchSlotDatabaseData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<CargoDescription> <Cargo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EndTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly InventoryData <Inventory>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InventoryRevealIdData <InventoryRevealId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CumulativePoints>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DynamicLineCount>k__BackingField; //Field offset: 0x48

	public IPrimitiveData<CargoDescription> Cargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> CumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> DynamicLineCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> EndTs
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

	public CargoOpenWorkbenchSlotDatabaseData() { }

	[CompilerGenerated]
	public IPrimitiveData<CargoDescription> get_Cargo() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CumulativePoints() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DynamicLineCount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EndTs() { }

	[CompilerGenerated]
	public InventoryData get_Inventory() { }

	[CompilerGenerated]
	public InventoryRevealIdData get_InventoryRevealId() { }

}

