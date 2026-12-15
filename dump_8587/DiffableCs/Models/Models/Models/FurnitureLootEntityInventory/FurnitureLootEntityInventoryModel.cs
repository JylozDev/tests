namespace Models.Models.FurnitureLootEntityInventory;

public class FurnitureLootEntityInventoryModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <ClanTag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventoryPagesModel <InventoryPagesModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoInventoryPagesModel <CargoInventoryPagesModel>k__BackingField; //Field offset: 0x30

	public CargoInventoryPagesModel CargoInventoryPagesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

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

	public InventoryPagesModel InventoryPagesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FurnitureLootEntityInventoryModel(int id, FurnitureLootEntityInventoryData data) { }

	[CompilerGenerated]
	public CargoInventoryPagesModel get_CargoInventoryPagesModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_ClanTag() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public InventoryPagesModel get_InventoryPagesModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_Name() { }

	public bool IsEmpty() { }

}

