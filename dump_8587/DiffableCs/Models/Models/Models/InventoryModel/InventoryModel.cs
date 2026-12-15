namespace Models.Models.InventoryModel;

public abstract class InventoryModel : IInventoryModel
{
	[CompilerGenerated]
	private readonly InventoryCellsSizeDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventorySlotsModel <Slots>k__BackingField; //Field offset: 0x18

	public override InventoryCellsSizeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public abstract int LinesCount
	{
		 get { } //Length: 0
	}

	public override IInventorySlotsModel Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int TakeOnlyLinesCount
	{
		 get { } //Length: 3
	}

	protected InventoryModel(InventoryData data, InventoryCellsSizeDescription inventoryCellsSizeDescription) { }

	[CompilerGenerated]
	public override InventoryCellsSizeDescription get_Description() { }

	public abstract int get_LinesCount() { }

	[CompilerGenerated]
	public override IInventorySlotsModel get_Slots() { }

	public override int get_TakeOnlyLinesCount() { }

	public override bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel) { }

}

