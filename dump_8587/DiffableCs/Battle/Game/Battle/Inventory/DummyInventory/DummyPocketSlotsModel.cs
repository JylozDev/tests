namespace Game.Battle.Inventory.DummyInventory;

[DefaultMember("Item")]
public class DummyPocketSlotsModel : ReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IPocketSlotsModel, IReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IReadOnlyDictionary<PocketSlotDescription, IPocketSlotModel>, IEnumerable<KeyValuePair`2<PocketSlotDescription, IPocketSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<PocketSlotDescription, IPocketSlotModel>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PocketSlotDescription, IPocketSlotModel> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPocketSlotModel <.ctor>b__0_0(PocketSlotDescription description) { }

	}


	public override IPocketSlotModel Item
	{
		 get { } //Length: 187
	}

	public DummyPocketSlotsModel() { }

	public override IPocketSlotModel get_Item(int index) { }

}

