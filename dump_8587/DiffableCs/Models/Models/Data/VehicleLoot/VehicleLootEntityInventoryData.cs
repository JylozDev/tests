namespace Models.Data.VehicleLoot;

public class VehicleLootEntityInventoryData : CompositeData
{
	[CompilerGenerated]
	private readonly InventoryData <Inventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InventoryRevealIdData <InventoryRevealId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoInventoryData <CargoInventory>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <OwnerNickname>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <OwnerClanTag>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PublicIdData <PublicId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DynamicLineCount>k__BackingField; //Field offset: 0x50

	public CargoInventoryData CargoInventory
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

	public IPrimitiveData<String> OwnerClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> OwnerNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PublicIdData PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleLootEntityInventoryData() { }

	[CompilerGenerated]
	public CargoInventoryData get_CargoInventory() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DynamicLineCount() { }

	[CompilerGenerated]
	public InventoryData get_Inventory() { }

	[CompilerGenerated]
	public InventoryRevealIdData get_InventoryRevealId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_OwnerClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_OwnerNickname() { }

	[CompilerGenerated]
	public PublicIdData get_PublicId() { }

}

