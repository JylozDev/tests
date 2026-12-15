namespace Game.Battle.CollectionDialog;

[DefaultMember("Item")]
public class CollectionSlotsModel : ReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IInventorySlotsModel, IReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IReadOnlyDictionary<InventorySlotDescription, IInventorySlotModel>, IEnumerable<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ReferenceMapData<InventorySlotDescription, InventorySlotData> data; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal IInventorySlotModel <.ctor>b__0(InventorySlotDescription description) { }

	}


	public override IInventorySlotModel Item
	{
		 get { } //Length: 124
	}

	public CollectionSlotsModel(ReferenceMapData<InventorySlotDescription, InventorySlotData> data, ReadOnlyEnum<InventorySlotDescription> descriptions) { }

	public override IInventorySlotModel get_Item(int index) { }

	public CollectionInventorySlotModel GetSlot(InventorySlotDescription description) { }

}

