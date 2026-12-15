namespace Game.Battle.Inventory.DirtyCashIncome;

public class DirtyCashIncomeModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"amount", "tsToCanShow"})]
	private readonly Dictionary<IInventorySlotModel, ValueTuple`2<Int32, Int64>> _newInventoryItems; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"endTickIndex", "slot", "addedAmount"})]
	private readonly Queue<ValueTuple`3<Int64, IInventorySlotModel, Int32>> _itemsToAdd; //Field offset: 0x18
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"amount", "tsToCanShow"})]
	private readonly ReadOnlyDictionaryNonAlloc<IInventorySlotModel, ValueTuple`2<Int32, Int64>> <NewInventoryItems>k__BackingField; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 60
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"amount", "tsToCanShow"})]
	public ReadOnlyDictionaryNonAlloc<IInventorySlotModel, ValueTuple`2<Int32, Int64>> NewInventoryItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long Peek
	{
		 get { } //Length: 79
	}

	public DirtyCashIncomeModel() { }

	public void Add(long endTickIndex, IInventorySlotModel slot, int amount) { }

	public int get_Count() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<IInventorySlotModel, ValueTuple`2<Int32, Int64>> get_NewInventoryItems() { }

	public long get_Peek() { }

	public void ReleaseByTime(long tsToCanShow) { }

	public void RemoveNewInventoryItem(IInventorySlotModel slotModel) { }

}

