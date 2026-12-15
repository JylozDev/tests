namespace Game.Battle.TargetHint;

public class TargetHintMarkerView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x20
	[SerializeField]
	private Image _image; //Field offset: 0x28
	[SerializeField]
	private StateGroup _stateGroup; //Field offset: 0x30

	public TargetHintMarkerView() { }

	public void SetActive(bool active) { }

	public void SetAlpha(float alphaNormalized) { }

	public void SetIsHovered(bool value) { }

	public void SetNormalizedPosition(Vector2 position) { }

	public void SetScale(float value) { }

}

