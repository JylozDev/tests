namespace Models.Models.InventorySlotsModel;

[DefaultMember("Item")]
public interface IInventorySlotsModel : IReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IReadOnlyDictionary<InventorySlotDescription, IInventorySlotModel>, IEnumerable<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<InventorySlotDescription, IInventorySlotModel>>
{

	public IInventorySlotModel Item
	{
		 get { } //Length: 0
	}

	public IInventorySlotModel get_Item(int index) { }

}

