namespace Models.Data.Settlement.Storage;

public class DatabaseStorageBoxData : CompositeData
{
	[CompilerGenerated]
	private readonly InventoryData <Inventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventoryRevealIdData <InventoryRevealId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BreachEntityData <BreachEntityData>k__BackingField; //Field offset: 0x30

	public BreachEntityData BreachEntityData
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

	public DatabaseStorageBoxData() { }

	[CompilerGenerated]
	public BreachEntityData get_BreachEntityData() { }

	[CompilerGenerated]
	public InventoryData get_Inventory() { }

	[CompilerGenerated]
	public InventoryRevealIdData get_InventoryRevealId() { }

}

