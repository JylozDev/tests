namespace Game.Battle.Inventory;

public class InventoryItemDurabilityView : MonoBehaviour, IItemDurabilityView
{
	[SerializeField]
	private ImageExtend[] _brokenIcons; //Field offset: 0x20

	public InventoryItemDurabilityView() { }

	public override void SetBroken(bool value) { }

}

