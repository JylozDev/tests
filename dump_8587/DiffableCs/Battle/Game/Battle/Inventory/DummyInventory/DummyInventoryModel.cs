namespace Game.Battle.Inventory.DummyInventory;

public class DummyInventoryModel : IInventoryModel
{
	[CompilerGenerated]
	private InventoryCellsSizeDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <LinesCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventorySlotsModel <Slots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly GroupsInventoryItemsModel <Groups>k__BackingField; //Field offset: 0x28

	public private override InventoryCellsSizeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GroupsInventoryItemsModel Groups
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int LinesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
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

	public DummyInventoryModel() { }

	[CompilerGenerated]
	public override InventoryCellsSizeDescription get_Description() { }

	[CompilerGenerated]
	public GroupsInventoryItemsModel get_Groups() { }

	[CompilerGenerated]
	public override int get_LinesCount() { }

	[CompilerGenerated]
	public override IInventorySlotsModel get_Slots() { }

	public override int get_TakeOnlyLinesCount() { }

	public void Set(IInventoryModel inventory) { }

	[CompilerGenerated]
	private void set_Description(InventoryCellsSizeDescription value) { }

	[CompilerGenerated]
	public void set_LinesCount(int value) { }

	public override bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel) { }

}

