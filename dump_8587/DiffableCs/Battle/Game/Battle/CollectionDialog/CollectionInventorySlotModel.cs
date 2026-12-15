namespace Game.Battle.CollectionDialog;

public class CollectionInventorySlotModel : IInventorySlotModel
{
	[CompilerGenerated]
	private readonly InventorySlotDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventoryItemModel <ItemModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventoryStackModel <StackModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IAmmoModel <AmmoModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IDurabilityModel <DurabilityModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ICumulativePointsModel <CumulativePointsModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CollectionInventoryStackModel <CollectionStackModel>k__BackingField; //Field offset: 0x40

	public override IAmmoModel AmmoModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionInventoryStackModel CollectionStackModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override ICumulativePointsModel CumulativePointsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InventorySlotDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDurabilityModel DurabilityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IInventoryItemModel ItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IInventoryStackModel StackModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionInventorySlotModel(InventorySlotData data, InventorySlotDescription description) { }

	[CompilerGenerated]
	public override IAmmoModel get_AmmoModel() { }

	[CompilerGenerated]
	public CollectionInventoryStackModel get_CollectionStackModel() { }

	[CompilerGenerated]
	public override ICumulativePointsModel get_CumulativePointsModel() { }

	[CompilerGenerated]
	public override InventorySlotDescription get_Description() { }

	[CompilerGenerated]
	public override IDurabilityModel get_DurabilityModel() { }

	[CompilerGenerated]
	public override IInventoryItemModel get_ItemModel() { }

	[CompilerGenerated]
	public override IInventoryStackModel get_StackModel() { }

	public override void Set(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override void Unset() { }

}

