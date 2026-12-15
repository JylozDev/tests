namespace Models.Models.PocketSlotModel;

public class PocketSlotModel : IPocketSlotModel
{
	[CompilerGenerated]
	private readonly PocketSlotDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventoryItemModel <ItemModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventoryStackModel <StackModel>k__BackingField; //Field offset: 0x20

	public override PocketSlotDescription Description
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

	public PocketSlotModel(PocketSlotData data, PocketSlotDescription description) { }

	[CompilerGenerated]
	public override PocketSlotDescription get_Description() { }

	[CompilerGenerated]
	public override IInventoryItemModel get_ItemModel() { }

	[CompilerGenerated]
	public override IInventoryStackModel get_StackModel() { }

	public override void Set(InventoryItemDescription item, int count) { }

	public override void Unset() { }

}

