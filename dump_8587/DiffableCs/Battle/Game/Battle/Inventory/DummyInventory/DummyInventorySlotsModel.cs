namespace Game.Battle.Inventory.DummyInventory;

[DefaultMember("Item")]
public class DummyInventorySlotsModel : ReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IInventorySlotsModel, IReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IReadOnlyDictionary<InventorySlotDescription, IInventorySlotModel>, IEnumerable<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InventorySlotDescription, IInventorySlotModel> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IInventorySlotModel <.ctor>b__0_0(InventorySlotDescription description) { }

	}


	public override IInventorySlotModel Item
	{
		 get { } //Length: 124
	}

	public DummyInventorySlotsModel() { }

	public override IInventorySlotModel get_Item(int index) { }

}

