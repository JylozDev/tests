namespace Game.Battle.Inventory;

public class BlockedSlotsModel
{
	private readonly Dictionary<IInventorySlotModel, Byte> _inventorySlots; //Field offset: 0x10
	private readonly Dictionary<IPocketSlotModel, Byte> _pocketSlots; //Field offset: 0x18
	private readonly Dictionary<IEquipSlotModel, Byte> _equipSlots; //Field offset: 0x20
	private readonly Dictionary<IInventorySlotModel, Byte> _externalInventorySlots; //Field offset: 0x28
	private readonly Dictionary<IInventorySlotModel, Byte> _traderSlots; //Field offset: 0x30
	private readonly Dictionary<IVehicleBenchSlotModel, Byte> _carBenchSlots; //Field offset: 0x38
	private readonly Dictionary<IVehicleBenchSlotModel, Byte> _helicopterBenchSlots; //Field offset: 0x40
	private readonly Dictionary<IInventoryItemModel, Byte> _carUpgradeSlots; //Field offset: 0x48
	private readonly Dictionary<BuilderSlotModel, Byte> _builderSlots; //Field offset: 0x50
	private readonly Dictionary<IInventorySlotModel, Byte> _copSalarySlots; //Field offset: 0x58
	private readonly Queue<ValueTuple`2<Int64, IItemMoveContext>> _timeline; //Field offset: 0x60

	public int Count
	{
		 get { } //Length: 60
	}

	public long Peek
	{
		 get { } //Length: 79
	}

	public BlockedSlotsModel() { }

	public void AddBlock(IItemMoveContext context) { }

	private void AddToCounter(Dictionary<T, Byte> counter, T slot) { }

	public void Dequeue() { }

	public int get_Count() { }

	public long get_Peek() { }

	public bool IsBlocked(IItemMoveContext context) { }

	public void RemoveBlock(IItemMoveContext context) { }

	public void RemoveBlockByTime(long tickIndex, IItemMoveContext slot) { }

	private void RemoveFromCounter(Dictionary<T, Byte> counter, T slot) { }

}

