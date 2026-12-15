namespace Models.Models.VehicleLootEntityInventory;

public class VehicleLootEntityInventoryModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventoryModel <Inventory>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InventoryRevealIdModel <InventoryRevealIdModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoInventoryModel <CargoInventoryModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <OwnerNickname>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <OwnerClanTag>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <PublicId>k__BackingField; //Field offset: 0x40

	public CargoInventoryModel CargoInventoryModel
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

	public IPrimitiveModel<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleLootEntityInventoryModel(int id, VehicleLootEntityInventoryData data) { }

	[CompilerGenerated]
	public CargoInventoryModel get_CargoInventoryModel() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IInventoryModel get_Inventory() { }

	[CompilerGenerated]
	public InventoryRevealIdModel get_InventoryRevealIdModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_OwnerClanTag() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_OwnerNickname() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_PublicId() { }

	public bool IsEmpty() { }

}

