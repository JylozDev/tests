namespace UI;

public class UiGraphTooltipView : MonoBehaviour
{
	[SerializeField]
	private GameObject _tooltipRoot; //Field offset: 0x20
	[SerializeField]
	private RectTransform _line; //Field offset: 0x28
	[SerializeField]
	private RectTransform _value; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Text>k__BackingField; //Field offset: 0x38

	public private TextMeshProUGUI Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public UiGraphTooltipView() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_Text() { }

	[CompilerGenerated]
	private void set_Text(TextMeshProUGUI value) { }

	public void SetActive(bool isActive) { }

	public void SetPosition(Vector2 position) { }

}

