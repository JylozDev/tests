namespace Game.Battle.TraderInventory;

[DefaultMember("Item")]
public class TraderSlotsModel : ReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IInventorySlotsModel, IReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IReadOnlyDictionary<InventorySlotDescription, IInventorySlotModel>, IEnumerable<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public ReferenceMapData<InventorySlotDescription, InventorySlotData> data; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal IInventorySlotModel <.ctor>b__0(InventorySlotDescription description) { }

	}

	private readonly Dictionary<InventorySlotDescription, BuyItemSlotModel> _traderModel; //Field offset: 0x18
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"tier", "startLine", "lineCount"})]
	private readonly List<ValueTuple`3<TierDescription, Int32, Int32>> <TierSlotPositions>k__BackingField; //Field offset: 0x20

	public override IInventorySlotModel Item
	{
		 get { } //Length: 124
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"tier", "startLine", "lineCount"})]
	public List<ValueTuple`3<TierDescription, Int32, Int32>> TierSlotPositions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TraderSlotsModel(ReferenceMapData<InventorySlotDescription, InventorySlotData> data, ReadOnlyEnum<InventorySlotDescription> descriptions) { }

	public void Clear() { }

	public override IInventorySlotModel get_Item(int index) { }

	[CompilerGenerated]
	public List<ValueTuple`3<TierDescription, Int32, Int32>> get_TierSlotPositions() { }

	public BuyItemSlotModel GetBuyItem(InventorySlotDescription index) { }

	public void Set(IInventorySlotModel slot, InventoryItemDescription buyItemDescription, int buyItemIndex, TierDescription tier) { }

	public void SetGroupPosition(TierDescription tier, int startLine, int lineCount) { }

}

