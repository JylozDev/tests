namespace Models.Models.BuildingLootEntityInventory;

public class BuilderLootEntityInventoryModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BuilderLootDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InventoryPagesModel <InventoryPagesModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoInventoryPagesModel <CargoInventoryPagesModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <StartEntityId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <OwnerNickname>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <OwnerClanTag>k__BackingField; //Field offset: 0x40

	public CargoInventoryPagesModel CargoInventoryPagesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderLootDescription Description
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

	public IPrimitiveModel<String> OwnerClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<String> OwnerNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> StartEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderLootEntityInventoryModel(int id, BuilderLootEntityInventoryData data) { }

	[CompilerGenerated]
	public CargoInventoryPagesModel get_CargoInventoryPagesModel() { }

	[CompilerGenerated]
	public BuilderLootDescription get_Description() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public InventoryPagesModel get_InventoryPagesModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_OwnerClanTag() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_OwnerNickname() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_StartEntityId() { }

	public bool IsEmpty() { }

}

