namespace Game.Battle.Inventory;

public class CollectionItemMoveContext : IInventoryItemMoveContext, IItemMoveContext
{
	private readonly EnumValue<CollectionTableSlotDescription> _collectionTableSlot; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IInventoryModel <Inventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IInventorySlotModel <Slot>k__BackingField; //Field offset: 0x28
	private readonly CollectionInventoryStackModel _collectionInventoryStackModel; //Field offset: 0x30

	public override int Ammo
	{
		 get { } //Length: 107
	}

	public CollectionItemSlotDescription CollectionSlotDescription
	{
		 get { } //Length: 27
	}

	public CollectionTableSlotDescription CollectionTableSlotDescription
	{
		 get { } //Length: 61
	}

	public override int Count
	{
		 get { } //Length: 26
	}

	public override int CumulativePoints
	{
		 get { } //Length: 107
	}

	public override int Durability
	{
		 get { } //Length: 107
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override IInventoryModel Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsFull
	{
		 get { } //Length: 32
	}

	public override IInventoryItemModel ItemModel
	{
		 get { } //Length: 73
	}

	public int NeedCount
	{
		 get { } //Length: 26
	}

	public override IRevealContainerModel RevealContainerModel
	{
		 get { } //Length: 137
	}

	public override bool Revealed
	{
		 get { } //Length: 3
	}

	public override IInventorySlotModel Slot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionItemMoveContext(CollectionInventoryModel inventory, InventorySlotDescription slotDescription, EnumValue<CollectionTableSlotDescription> collectionTableSlot) { }

	public override int get_Ammo() { }

	public CollectionItemSlotDescription get_CollectionSlotDescription() { }

	public CollectionTableSlotDescription get_CollectionTableSlotDescription() { }

	public override int get_Count() { }

	public override int get_CumulativePoints() { }

	public override int get_Durability() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public override IInventoryModel get_Inventory() { }

	public bool get_IsFull() { }

	public override IInventoryItemModel get_ItemModel() { }

	public int get_NeedCount() { }

	public override IRevealContainerModel get_RevealContainerModel() { }

	public override bool get_Revealed() { }

	[CompilerGenerated]
	public override IInventorySlotModel get_Slot() { }

}

