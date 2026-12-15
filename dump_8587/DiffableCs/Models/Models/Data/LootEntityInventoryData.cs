namespace Models.Data;

public class LootEntityInventoryData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly PublicIdData <PublicId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InventoryData <Inventory>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InventoryRevealIdData <InventoryRevealId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DynamicLineCount>k__BackingField; //Field offset: 0x48

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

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

	public IPrimitiveData<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PublicIdData PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootEntityInventoryData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DynamicLineCount() { }

	[CompilerGenerated]
	public InventoryData get_Inventory() { }

	[CompilerGenerated]
	public InventoryRevealIdData get_InventoryRevealId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Name() { }

	[CompilerGenerated]
	public PublicIdData get_PublicId() { }

}

