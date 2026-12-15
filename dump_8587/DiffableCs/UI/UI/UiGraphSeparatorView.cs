namespace UI;

public class UiGraphSeparatorView : MonoBehaviour
{
	[SerializeField]
	private StateGroup _highlightedStateGroup; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private RectTransform <TextRect>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Text>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private AlphaTextTweenAnimation _textAnimation; //Field offset: 0x38
	private Nullable<Boolean> _isHighlighted; //Field offset: 0x40
	private Nullable<Boolean> _isTextVisible; //Field offset: 0x42

	public private TextMeshProUGUI Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform TextRect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public UiGraphSeparatorView() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_Text() { }

	[CompilerGenerated]
	public RectTransform get_TextRect() { }

	public void ResetTextVisibleState() { }

	[CompilerGenerated]
	private void set_Text(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_TextRect(RectTransform value) { }

	public void SetHighlightedState(bool isHighlighted) { }

	public void SetTextVisibility(bool isVisible) { }

}

