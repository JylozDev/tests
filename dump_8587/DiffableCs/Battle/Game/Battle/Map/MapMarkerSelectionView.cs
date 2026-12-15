namespace Game.Battle.Map;

public class MapMarkerSelectionView : MonoBehaviour, IComponentContent
{
	[SerializeField]
	private SpriteRenderer _topRightSelection; //Field offset: 0x20
	[SerializeField]
	private SpriteRenderer _botRightSelection; //Field offset: 0x28
	[SerializeField]
	private SpriteRenderer _botLeftSelection; //Field offset: 0x30
	[SerializeField]
	private SpriteRenderer _topLeftSelection; //Field offset: 0x38
	[SerializeField]
	private Transform _topRightSelectionTransform; //Field offset: 0x40
	[SerializeField]
	private Transform _botRightSelectionTransform; //Field offset: 0x48
	[SerializeField]
	private Transform _botLeftSelectionTransform; //Field offset: 0x50
	[SerializeField]
	private Transform _topLeftSelectionTransform; //Field offset: 0x58
	private Renderer[] _renderers; //Field offset: 0x60
	private bool _isEnabled; //Field offset: 0x68

	public Renderer[] Renderers
	{
		 get { } //Length: 426
	}

	public MapMarkerSelectionView() { }

	public Renderer[] get_Renderers() { }

	public override void ResetOnDisposeContent() { }

	public void SetEnabled(bool isEnabled) { }

	public void SetSelectionLocalScale(float scale) { }

	public void UpdateSelectionPosition(Vector2 size) { }

}

