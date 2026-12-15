namespace Models.Models.AmmoItems;

public class AmmoItemsModel
{
	private readonly Dictionary<AmmoDescription, InventoryItemDescription> _ammoItems; //Field offset: 0x10

	public AmmoItemsModel() { }

	public InventoryItemDescription GetAmmoItem(AmmoDescription ammoDescription) { }

}

