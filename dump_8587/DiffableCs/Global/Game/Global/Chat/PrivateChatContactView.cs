namespace Game.Global.Chat;

public class PrivateChatContactView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private TMP_Text <TextLabel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private Image _notification; //Field offset: 0x30
	[SerializeField]
	private GraphicsPalette[] _colorGraphics; //Field offset: 0x38
	private RectTransform _rectTransform; //Field offset: 0x40
	private PaletteColor _lastColor; //Field offset: 0x48

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 112
	}

	public private TMP_Text TextLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PrivateChatContactView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	public TMP_Text get_TextLabel() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_TextLabel(TMP_Text value) { }

	public void SetColor(PaletteColor color) { }

	public void SetNotificationVisible(bool isVisible) { }

}

