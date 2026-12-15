namespace Models.Data.Settlement.Shelving;

public class DatabaseShelvingData : CompositeData
{
	[CompilerGenerated]
	private readonly CargoInventoryData <CargoInventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BreachEntityData <BreachData>k__BackingField; //Field offset: 0x28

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

	public DatabaseShelvingData() { }

	[CompilerGenerated]
	public BreachEntityData get_BreachData() { }

	[CompilerGenerated]
	public CargoInventoryData get_CargoInventory() { }

}

