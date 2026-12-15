namespace Game.Global.UI;

public class ResourcePopupView : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x20
	[SerializeField]
	private GraphicsPalette _textPalette; //Field offset: 0x28
	[SerializeField]
	private AlphaCanvasGroupTweenAnimation _canvasAnimation; //Field offset: 0x30
	[SerializeField]
	private PositionTweenAnimation _positiveAnimation; //Field offset: 0x38
	[SerializeField]
	private PositionTweenAnimation _negativeAnimation; //Field offset: 0x40
	[SerializeField]
	private ColorStyleViewDescription _colorStyle; //Field offset: 0x48
	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x50

	public bool IsPlaying
	{
		 get { } //Length: 27
	}

	public ResourcePopupView() { }

	public bool get_IsPlaying() { }

	private void OnDisable() { }

	public void SetMoneyAndPlay(Money money) { }

	public void SetRectPosition(Vector2 position) { }

	public void SetValueAndPlay(int value) { }

	private void StartAnimation(bool isPositive) { }

}

