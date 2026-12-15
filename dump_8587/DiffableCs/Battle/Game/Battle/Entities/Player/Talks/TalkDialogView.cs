namespace Game.Battle.Entities.Player.Talks;

public class TalkDialogView : MonoBehaviour
{
	private PointerButtonView[] _pointerButtonViews; //Field offset: 0x20
	[SerializeField]
	private GameObject _variantsContainer; //Field offset: 0x28
	[SerializeField]
	private Image _fadeImage; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GameObject <VariantsHint>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private UseHintView[] <Variants>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Name>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <Phrase>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ManualSkipButton>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private GameObject <ManualSkipArrow>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <VariantContainerIsVisible>k__BackingField; //Field offset: 0x68

	public PointerButtonView[] Hints
	{
		 get { } //Length: 343
	}

	public private GameObject ManualSkipArrow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView ManualSkipButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI Phrase
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool VariantContainerIsVisible
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private UseHintView[] Variants
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject VariantsHint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TalkDialogView() { }

	private void Awake() { }

	public void ChangeVisibilityVariants(bool visible) { }

	public PointerButtonView[] get_Hints() { }

	[CompilerGenerated]
	public GameObject get_ManualSkipArrow() { }

	[CompilerGenerated]
	public ClickButtonView get_ManualSkipButton() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_Name() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_Phrase() { }

	[CompilerGenerated]
	public bool get_VariantContainerIsVisible() { }

	[CompilerGenerated]
	public UseHintView[] get_Variants() { }

	[CompilerGenerated]
	public GameObject get_VariantsHint() { }

	[CompilerGenerated]
	private void set_ManualSkipArrow(GameObject value) { }

	[CompilerGenerated]
	private void set_ManualSkipButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Name(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_Phrase(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_VariantContainerIsVisible(bool value) { }

	[CompilerGenerated]
	private void set_Variants(UseHintView[] value) { }

	[CompilerGenerated]
	private void set_VariantsHint(GameObject value) { }

	public void SetFade(float alpha) { }

	public void SetPhraseSize(float size) { }

}

