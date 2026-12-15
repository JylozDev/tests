namespace Models.Data.Settlement.Shelving;

public class ShelvingData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsOpened>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoInventoryData <CargoInventory>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BreachEntityData <BreachData>k__BackingField; //Field offset: 0x30

	public BreachEntityData BreachData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryData CargoInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsOpened
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShelvingData(DatabaseShelvingData data) { }

	[CompilerGenerated]
	public BreachEntityData get_BreachData() { }

	[CompilerGenerated]
	public CargoInventoryData get_CargoInventory() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsOpened() { }

}

