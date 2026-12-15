namespace Game.Battle.Markers;

public class MarkerView : MonoBehaviour, IComponentContent
{
	[Header("General")]
	[SerializeField]
	private CanvasGroup _group; //Field offset: 0x20
	[SerializeField]
	private RectTransform _rectTransform; //Field offset: 0x28
	[SerializeField]
	private Image _image; //Field offset: 0x30
	[SerializeField]
	private GraphicsPalette _imagePalette; //Field offset: 0x38
	[SerializeField]
	private GameObject _arrowGameobject; //Field offset: 0x40
	[SerializeField]
	private GraphicsPalette _backgroundPalette; //Field offset: 0x48
	[Header("Distance View")]
	[SerializeField]
	private LocalizeStringEvent _distanceLoc; //Field offset: 0x50
	[SerializeField]
	private GameObject _distanceContainer; //Field offset: 0x58
	[SerializeField]
	private float _activeDistanceContainerAngle; //Field offset: 0x60
	[Header("Blink Animation")]
	[SerializeField]
	protected Animation _blinkAnimation; //Field offset: 0x68
	[SerializeField]
	private AnimationClip _oneShotAnimation; //Field offset: 0x70
	[SerializeField]
	private AnimationClip _loopAnimation; //Field offset: 0x78
	[SerializeField]
	private GraphicsPalette _blinkPalette; //Field offset: 0x80
	[SerializeField]
	private Image _blink; //Field offset: 0x88
	[Header("Glow Animation")]
	[SerializeField]
	protected Animation _glowAnimation; //Field offset: 0x90
	[SerializeField]
	private GraphicsPalette _glowPalette; //Field offset: 0x98
	private bool _isInited; //Field offset: 0xA0
	private bool _hasDistanceView; //Field offset: 0xA1
	private RectTransform _arrowTransform; //Field offset: 0xA8
	private Variable<Int32> _distanceVariable; //Field offset: 0xB0
	private RectTransform _distanceContainerTransform; //Field offset: 0xB8
	private RectTransform _distanceLabelTransform; //Field offset: 0xC0
	private Vector2 _distanceContainerSize; //Field offset: 0xC8
	private bool _blinkAnimationIsPlaying; //Field offset: 0xD0
	private bool _glowAnimationIsPlaying; //Field offset: 0xD1

	public float Alpha
	{
		 get { } //Length: 29
		 set { } //Length: 84
	}

	public MarkerView() { }

	private void Awake() { }

	public float get_Alpha() { }

	private void OnDisable() { }

	public void PlayBlinkAnimation(PaletteColor color, bool isLooped) { }

	public void PlayGlowAnimation(PaletteColor paletteColor) { }

	public override void ResetOnDisposeContent() { }

	public void set_Alpha(float value) { }

	public void SetArrowRotate(float angle) { }

	public void SetBackground(PaletteColor color) { }

	public void SetBackgroundScale(float scale) { }

	public void SetDistance(int distance) { }

	public void SetDistanceVisible(bool isVisible) { }

	public void SetIcon(Sprite sprite, PaletteColor color) { }

	public void SetIconScale(float scale) { }

	public void SetPosition(Vector2 position) { }

	public void SetScale(float scale) { }

	public void ShowArrow(bool isActive) { }

	public void StopBlinkAnimation() { }

	public void StopGlowAnimation() { }

}

