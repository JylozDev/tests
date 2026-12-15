namespace Game.Battle.Inventory;

public class PocketsUiView : MonoBehaviour
{
	[SerializeField]
	private InventoryItemView[] _inventoryItemView; //Field offset: 0x20
	[SerializeField]
	private DropAreaView[] _dropAreaViews; //Field offset: 0x28

	public PocketsUiView() { }

	public DropAreaView GetDropAreaView(int index) { }

	public InventoryItemView GetView(int index) { }

}

