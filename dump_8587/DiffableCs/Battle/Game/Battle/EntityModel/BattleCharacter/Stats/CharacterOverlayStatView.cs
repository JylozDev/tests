namespace Game.Battle.EntityModel.BattleCharacter.Stats;

[RequireComponent(typeof(RectTransform))]
public class CharacterOverlayStatView : MonoBehaviour
{
	internal enum VisibleState : int
	{
		Default = 0,
		Hide = 1,
		ArrowLeft = 2,
		ArrowRight = 3,
		ArrowUp = 4,
		ArrowDown = 5,
		ArrowLeftStatus = 6,
		ArrowRightStatus = 7,
		ArrowUpStatus = 8,
		ArrowDownStatus = 9,
	}

	[SerializeField]
	private AnimationCurve _scaleByDistance; //Field offset: 0x20
	[SerializeField]
	private StateElementBase _visibleState; //Field offset: 0x28
	[SerializeField]
	private StateElementBase _statusState; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup _nicknameContainerCanvasGroup; //Field offset: 0x38
	[Header("Party")]
	[SerializeField]
	private GameObject _partyIndicator; //Field offset: 0x40
	[SerializeField]
	private GraphicsPalette _partyIndicatorPalette; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Nickname")]
	[SerializeField]
	private TextLabel<String, String> <Nickname>k__BackingField; //Field offset: 0x50
	[SerializeField]
	private GameObject _nickname; //Field offset: 0x58
	[SerializeField]
	private GraphicsPalette _nicknamePalette; //Field offset: 0x60
	[SerializeField]
	private PaletteColor _nicknameDefaultColor; //Field offset: 0x68
	[Header("Voice")]
	[SerializeField]
	private GameObject _voiceIndicator; //Field offset: 0x70
	[Header("Overlay")]
	[SerializeField]
	private Image _progress; //Field offset: 0x78
	[SerializeField]
	private TweenGroup _reviveGlowAnimation; //Field offset: 0x80
	[SerializeField]
	private float _reviveGlowAnimTime; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Money> <BribeAmountText>k__BackingField; //Field offset: 0x90
	[SerializeField]
	private TweenGroup _bribeAmountChangeAnimation; //Field offset: 0x98
	private RectTransform _rectTransform; //Field offset: 0xA0
	private bool _nicknameVisible; //Field offset: 0xA8
	private bool _indicatorVisible; //Field offset: 0xA9
	private Nullable<Boolean> _isVoiceIndicatorVisible; //Field offset: 0xAA
	private PaletteColor _nicknameColor; //Field offset: 0xB0
	private float _nicknameContainerAlpha; //Field offset: 0xB8
	private long _bribeAmount; //Field offset: 0xC0

	[Header("Bribe")]
	private TextLabel<Money> BribeAmountText
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private TextLabel<String, String> Nickname
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private RectTransform RectTransform
	{
		private get { } //Length: 131
	}

	public float ReviveGlowDuration
	{
		 get { } //Length: 9
	}

	public CharacterOverlayStatView() { }

	public void ClearScaleOnDistance() { }

	[CompilerGenerated]
	private TextLabel<Money> get_BribeAmountText() { }

	[CompilerGenerated]
	private TextLabel<String, String> get_Nickname() { }

	private RectTransform get_RectTransform() { }

	public float get_ReviveGlowDuration() { }

	public void Reset() { }

	private void ResetReviveGlow() { }

	[CompilerGenerated]
	private void set_BribeAmountText(TextLabel<Money> value) { }

	[CompilerGenerated]
	private void set_Nickname(TextLabel<String, String> value) { }

	public void SetBribeAmount(Money amount) { }

	public void SetNickname(string clanTag, string nickname, bool nicknameVisible, bool indicatorVisible, PaletteColor color, float nicknameContainerAlpha) { }

	public void SetPosition(Vector2 anchoredPosition) { }

	public void SetProgress(float progress) { }

	public void SetReviveGlowProgress(float progress) { }

	public void SetScaleOnDistance(float distance) { }

	public void SetStatus(CharacterStatus status) { }

	public void SetVisibleState(VisibleState state) { }

	public void SetVoiceChatIndicator(bool isVoiceIndicatorVisible) { }

}

