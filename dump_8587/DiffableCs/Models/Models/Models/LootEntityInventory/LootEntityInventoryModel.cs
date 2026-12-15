namespace Models.Models.LootEntityInventory;

public class LootEntityInventoryModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <ClanTag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <PublicId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IInventoryModel <Inventory>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InventoryRevealIdModel <InventoryRevealIdModel>k__BackingField; //Field offset: 0x38

	public IPrimitiveModel<String> ClanTag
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

	public InventoryRevealIdModel InventoryRevealIdModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootEntityInventoryModel(int id, LootEntityInventoryData data) { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_ClanTag() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IInventoryModel get_Inventory() { }

	[CompilerGenerated]
	public InventoryRevealIdModel get_InventoryRevealIdModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_Name() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_PublicId() { }

}

