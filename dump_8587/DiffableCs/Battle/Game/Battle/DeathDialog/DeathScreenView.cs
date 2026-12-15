namespace Game.Battle.DeathDialog;

public class DeathScreenView : MonoBehaviour
{
	private static readonly int _grayscale; //Field offset: 0x0
	private static readonly int _blurredImageBlend; //Field offset: 0x4
	private static readonly int _useTextureAlpha; //Field offset: 0x8
	[CompilerGenerated]
	[Header("Main")]
	[SerializeField]
	private ClickableButtonWithLoadingView[] <Buttons>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<DeathType> <DeathTypeState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int64> <AutoTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int64> <CooldownTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GameObject <AutoTimeContent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private GameObject <CooldownTimeContent>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private LocalizeStringEvent _title; //Field offset: 0x50
	[SerializeField]
	private LocalizeStringEvent _description; //Field offset: 0x58
	[SerializeField]
	private TMP_Text[] _nicknameTexts; //Field offset: 0x60
	[SerializeField]
	private TMP_Text _contextMenuNicknameText; //Field offset: 0x68
	[SerializeField]
	private StateElementBase _nicknameState; //Field offset: 0x70
	[SerializeField]
	private StateElementBase _interactiveState; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Tips")]
	[SerializeField]
	private GameObject <KilledByCopTips>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[Header("Context menu")]
	[SerializeField]
	private ClickButtonView <ContextMenuButton>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <ContextMenuContainer>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <ReportButton>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <AddToBlackListButton>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <RemoveFromBlackListButton>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Header("ScreenShoot with grayscale")]
	[SerializeField]
	private RawImage <ScreenBg>k__BackingField; //Field offset: 0xB0
	[SerializeField]
	private PaletteColor _toPaletteColor; //Field offset: 0xB8
	[SerializeField]
	private Material _grayscaleMaterial; //Field offset: 0xC0
	[SerializeField]
	private GameObject _screenShootTypeContainer; //Field offset: 0xC8
	[CompilerGenerated]
	[Header("UIBlur with grayscale")]
	[SerializeField]
	private Image <UIBlurBg>k__BackingField; //Field offset: 0xD0
	[SerializeField]
	private float _toBlur; //Field offset: 0xD8
	[SerializeField]
	private Material _blurredMaterial; //Field offset: 0xE0
	[SerializeField]
	private GameObject _uiBlurTypeContainer; //Field offset: 0xE8
	private Material _instantBlurredMaterial; //Field offset: 0xF0
	private Material _instantGrayscaleMaterial; //Field offset: 0xF8

	public private ButtonView AddToBlackListButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int64> AutoTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject AutoTimeContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickableButtonWithLoadingView[] Buttons
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView ContextMenuButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RectTransform ContextMenuContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int64> CooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject CooldownTimeContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<DeathType> DeathTypeState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject KilledByCopTips
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private ButtonView RemoveFromBlackListButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ButtonView ReportButton
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RawImage ScreenBg
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Image UIBlurBg
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private static DeathScreenView() { }

	public DeathScreenView() { }

	[CompilerGenerated]
	public ButtonView get_AddToBlackListButton() { }

	[CompilerGenerated]
	public TextLabel<Int64> get_AutoTime() { }

	[CompilerGenerated]
	public GameObject get_AutoTimeContent() { }

	[CompilerGenerated]
	public ClickableButtonWithLoadingView[] get_Buttons() { }

	[CompilerGenerated]
	public ClickButtonView get_ContextMenuButton() { }

	[CompilerGenerated]
	public RectTransform get_ContextMenuContainer() { }

	[CompilerGenerated]
	public TextLabel<Int64> get_CooldownTime() { }

	[CompilerGenerated]
	public GameObject get_CooldownTimeContent() { }

	[CompilerGenerated]
	public EnumStateElement<DeathType> get_DeathTypeState() { }

	[CompilerGenerated]
	public GameObject get_KilledByCopTips() { }

	[CompilerGenerated]
	public ButtonView get_RemoveFromBlackListButton() { }

	[CompilerGenerated]
	public ButtonView get_ReportButton() { }

	[CompilerGenerated]
	public RawImage get_ScreenBg() { }

	[CompilerGenerated]
	public Image get_UIBlurBg() { }

	public void HideNickname() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void set_AddToBlackListButton(ButtonView value) { }

	[CompilerGenerated]
	private void set_AutoTime(TextLabel<Int64> value) { }

	[CompilerGenerated]
	private void set_AutoTimeContent(GameObject value) { }

	[CompilerGenerated]
	private void set_Buttons(ClickableButtonWithLoadingView[] value) { }

	[CompilerGenerated]
	private void set_ContextMenuButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_ContextMenuContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_CooldownTime(TextLabel<Int64> value) { }

	[CompilerGenerated]
	private void set_CooldownTimeContent(GameObject value) { }

	[CompilerGenerated]
	private void set_DeathTypeState(EnumStateElement<DeathType> value) { }

	[CompilerGenerated]
	private void set_KilledByCopTips(GameObject value) { }

	[CompilerGenerated]
	private void set_RemoveFromBlackListButton(ButtonView value) { }

	[CompilerGenerated]
	private void set_ReportButton(ButtonView value) { }

	[CompilerGenerated]
	private void set_ScreenBg(RawImage value) { }

	[CompilerGenerated]
	private void set_UIBlurBg(Image value) { }

	public void SetBlur(float value) { }

	public void SetDescription(LocalizedString description) { }

	public void SetGrayscale(float value) { }

	public void SetScreenShootWithGrayscaleType() { }

	public void SetTitle(LocalizedString title) { }

	public void SetUIBlurWithGrayscaleType() { }

	public void ShowNickname(string nickname, string contextMenuNickname) { }

}

