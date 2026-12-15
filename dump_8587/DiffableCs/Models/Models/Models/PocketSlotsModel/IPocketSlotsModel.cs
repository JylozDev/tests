namespace Models.Models.PocketSlotsModel;

[DefaultMember("Item")]
public interface IPocketSlotsModel : IReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IReadOnlyDictionary<PocketSlotDescription, IPocketSlotModel>, IEnumerable<KeyValuePair`2<PocketSlotDescription, IPocketSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<PocketSlotDescription, IPocketSlotModel>>
{

	public IPocketSlotModel Item
	{
		 get { } //Length: 0
	}

	public IPocketSlotModel get_Item(int index) { }

}

