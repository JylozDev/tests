namespace UI;

public class HighlightAnimationView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x20
	[SerializeField]
	private Animation _pointerAnimation; //Field offset: 0x28
	private Nullable<Boolean> _isActive; //Field offset: 0x30

	public HighlightAnimationView() { }

	private void OnEnable() { }

	public void SetState(bool isActive) { }

	public void SetTarget(RectTransform target, bool shouldChangeSize = false) { }

}

