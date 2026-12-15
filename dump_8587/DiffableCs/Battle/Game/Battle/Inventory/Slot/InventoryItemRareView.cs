namespace Game.Battle.Inventory.Slot;

public class InventoryItemRareView : MonoBehaviour, IItemRareView
{
	[SerializeField]
	private RareView[] _rareViews; //Field offset: 0x20

	public InventoryItemRareView() { }

	public override void SetRarity(RarityItem rarity) { }

}

