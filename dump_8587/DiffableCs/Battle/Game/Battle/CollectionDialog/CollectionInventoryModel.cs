namespace Game.Battle.CollectionDialog;

public class CollectionInventoryModel : IInventoryModel
{
	private readonly ICollectionTableModel _collectionModel; //Field offset: 0x10
	private readonly CollectionSlotsModel _slots; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x20

	public override InventoryCellsSizeDescription Description
	{
		 get { } //Length: 82
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override int LinesCount
	{
		 get { } //Length: 91
	}

	public override IInventorySlotsModel Slots
	{
		 get { } //Length: 5
	}

	public override int TakeOnlyLinesCount
	{
		 get { } //Length: 3
	}

	public CollectionInventoryModel(int id, ICollectionTableModel collectionModel) { }

	public CollectionDescription CollectionDescription(CollectionTableSlotDescription tableSlotDescription) { }

	public override InventoryCellsSizeDescription get_Description() { }

	[CompilerGenerated]
	public int get_Id() { }

	public override int get_LinesCount() { }

	public override IInventorySlotsModel get_Slots() { }

	public override int get_TakeOnlyLinesCount() { }

	public CollectionInventorySlotModel GetSlot(InventorySlotDescription description) { }

	public void SetCollectionTableSlot(CollectionTableSlotDescription collectionTableSlot) { }

	public override bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel) { }

}

