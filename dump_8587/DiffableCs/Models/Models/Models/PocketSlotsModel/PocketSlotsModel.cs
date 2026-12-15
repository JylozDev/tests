namespace Models.Models.PocketSlotsModel;

[DefaultMember("Item")]
public class PocketSlotsModel : ReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IPocketSlotsModel, IReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IReadOnlyDictionary<PocketSlotDescription, IPocketSlotModel>, IEnumerable<KeyValuePair`2<PocketSlotDescription, IPocketSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<PocketSlotDescription, IPocketSlotModel>>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ReferenceMapData<PocketSlotDescription, PocketSlotData> data; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal IPocketSlotModel <.ctor>b__0(PocketSlotDescription config) { }

	}


	public override IPocketSlotModel Item
	{
		 get { } //Length: 187
	}

	public PocketSlotsModel(ReferenceMapData<PocketSlotDescription, PocketSlotData> data) { }

	public override IPocketSlotModel get_Item(int index) { }

}

