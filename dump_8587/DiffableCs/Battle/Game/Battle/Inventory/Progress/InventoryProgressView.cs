namespace Game.Battle.Inventory.Progress;

public class InventoryProgressView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _transformProgress; //Field offset: 0x20
	[SerializeField]
	private RectTransform _transform; //Field offset: 0x28
	private float _progress; //Field offset: 0x30
	private Vector2 _size; //Field offset: 0x34

	public InventoryProgressView() { }

	public void SetPosition(Vector2 position) { }

	public void SetProgress(float progress) { }

	public void SetSize(Vector2 value) { }

}

