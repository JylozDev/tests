namespace Game.Battle.Inventory;

public class DragShadowView : MonoBehaviour
{
	[SerializeField]
	private ColorStyleViewDescription _color; //Field offset: 0x20
	[SerializeField]
	private RectTransform _transform; //Field offset: 0x28
	[SerializeField]
	private GraphicsPalette _palette; //Field offset: 0x30

	public DragShadowView() { }

	public void SetPosition(Vector2 position) { }

	public void SetSize(Vector2 value) { }

	public void SetState(bool isValid) { }

}

