namespace Game.Battle.Achievement.StickerFx;

public class StickerFxView : MonoBehaviour
{
	private static readonly int _unrevealedState; //Field offset: 0x0
	private static readonly int _applyState; //Field offset: 0x4
	private static readonly int _revealedState; //Field offset: 0x8
	private static readonly int _onState; //Field offset: 0xC
	private static readonly int _isHoveredId; //Field offset: 0x10
	private static readonly int _isPressedId; //Field offset: 0x14
	[CompilerGenerated]
	[SerializeField]
	private UISoundEventView <SoundEventView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x28
	[SerializeField]
	private Image _silhouette; //Field offset: 0x30
	[SerializeField]
	private Image _sticker; //Field offset: 0x38
	[SerializeField]
	private Image _shine; //Field offset: 0x40
	[SerializeField]
	private Image _glow; //Field offset: 0x48
	[SerializeField]
	private Image _shadow; //Field offset: 0x50
	[SerializeField]
	private Animator _animator; //Field offset: 0x58
	private bool _isHovered; //Field offset: 0x60
	private bool _isSelected; //Field offset: 0x61
	private int _hoverLayer; //Field offset: 0x64
	private int _pressLayer; //Field offset: 0x68

	public bool IsApplyPlaying
	{
		 get { } //Length: 208
	}

	public private UISoundEventView SoundEventView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static StickerFxView() { }

	public StickerFxView() { }

	private void ApplyGlowSdfSize() { }

	private void Awake() { }

	public bool get_IsApplyPlaying() { }

	[CompilerGenerated]
	public UISoundEventView get_SoundEventView() { }

	private bool IsAnimationFinished() { }

	private bool IsLayerOn(int layer) { }

	private void LateUpdate() { }

	private void OnRectTransformDimensionsChange() { }

	public void PlayApply() { }

	private void PlayState(int stateHash) { }

	[CompilerGenerated]
	private void set_SoundEventView(UISoundEventView value) { }

	public void SetHovered(bool isHovered) { }

	public void SetRevealed(bool isRevealed) { }

	public void SetSelected(bool isSelected) { }

	public void SetSprites(Sprite sticker, Sprite glowSdf) { }

}

