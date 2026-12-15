namespace Game.Global.Chat;

public class ChatMessageView : MonoBehaviour
{
	[SerializeField]
	private TMP_Text _time; //Field offset: 0x20
	[SerializeField]
	private TextLabel<String, String, String> _message; //Field offset: 0x28
	[EnumInfo(typeof(ParseSafety))]
	[SerializeField]
	private EnumStateElement<ParseSafety> _safetyState; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TextHyperlinkView <Hyperlink>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private GraphicsPalette <Background>k__BackingField; //Field offset: 0x48
	private RectTransform _rectTransform; //Field offset: 0x50

	public private GraphicsPalette Background
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextHyperlinkView Hyperlink
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 122
	}

	public ChatMessageView() { }

	[CompilerGenerated]
	public GraphicsPalette get_Background() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public TextHyperlinkView get_Hyperlink() { }

	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	private void set_Background(GraphicsPalette value) { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Hyperlink(TextHyperlinkView value) { }

	public void SetContext(ChatMessageContext context) { }

	public void SetUnderlineRenderer(UnderlineRenderer underlineRenderer) { }

}

