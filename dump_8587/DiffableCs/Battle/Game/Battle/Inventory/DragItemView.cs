namespace Game.Battle.Inventory;

public class DragItemView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _transform; //Field offset: 0x20
	[SerializeField]
	private ImageExtend _icon; //Field offset: 0x28

	public DragItemView() { }

	public void SetIcon(Sprite sprite) { }

	public void SetPosition(Vector3 position) { }

	public void SetSize(Vector2 size) { }

}

