namespace Models.Models.StorageBoxInventory;

public class StorageBoxInventoryModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InventoryRevealIdModel <InventoryRevealIdModel>k__BackingField; //Field offset: 0x20

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public IInventoryModel InventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryRevealIdModel InventoryRevealIdModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageBoxInventoryModel(int id, StorageBoxInventoryData data, StorageDescription storageDescription) { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IInventoryModel get_InventoryModel() { }

	[CompilerGenerated]
	public InventoryRevealIdModel get_InventoryRevealIdModel() { }

}

