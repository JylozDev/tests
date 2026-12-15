namespace Models.References.Collection;

[BinarySerializable]
public struct CollectionRequiredItem
{
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemDescriptionFunc>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <SlotIndex>k__BackingField; //Field offset: 0x10

	public int Count
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public InventoryItemDescription ItemDescription
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemDescriptionFunc
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public InventorySlotDescription Slot
	{
		 get { } //Length: 75
	}

	public int SlotIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
	}

	public CollectionRequiredItem(Func<InventoryItemDescription> itemDescriptionFunc, int count, int slotIndex) { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Count() { }

	public InventoryItemDescription get_ItemDescription() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Func<InventoryItemDescription> get_ItemDescriptionFunc() { }

	public InventorySlotDescription get_Slot() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_SlotIndex() { }

}

