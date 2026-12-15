namespace Game.Global.TooltipHintButton;

public class TooltipHintButtonView
{
	[SerializeField]
	[Tooltip("Текст с названием действия (разделить, выбросить, использовать...)")]
	private LocalizeStringEvent _title; //Field offset: 0x10
	[SerializeField]
	private GameObject _holdArrow; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Иконки действий (компьютерная мышь с подсвеченными кнопками)")]
	private GameObjectComponent<Image> _hintIcon; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Текст дейтсвий (ALT, SHIFT, CTRL...)")]
	private GameObjectComponent<TextMeshProUGUI> _hintText; //Field offset: 0x28
	[SerializeField]
	private GameObject _hintContainer; //Field offset: 0x30
	[SerializeField]
	private GameObject _hintSplitContainer; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <BackHint>k__BackingField; //Field offset: 0x40

	public private ClickButtonView BackHint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TooltipHintButtonView() { }

	public void ActivateBackHint() { }

	public void ActivateTextHint(LocalizedString title, InputAction inputAction) { }

	public void Deactivate() { }

	[CompilerGenerated]
	public ClickButtonView get_BackHint() { }

	private string GetHintText(InputAction inputAction) { }

	[CompilerGenerated]
	private void set_BackHint(ClickButtonView value) { }

}

