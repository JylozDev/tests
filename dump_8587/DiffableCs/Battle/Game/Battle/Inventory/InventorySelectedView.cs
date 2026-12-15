namespace Game.Battle.Inventory;

public class InventorySelectedView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _transform; //Field offset: 0x20
	[SerializeField]
	private Vector2 _offset; //Field offset: 0x28

	public InventorySelectedView() { }

	public void ResetAnchorPosition() { }

}

