namespace Game.Battle.Map;

public class MapMarkerView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private SpriteRenderer <MarkerRenderer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private MarkerHeightIndicatorView <HeightIndicatorView>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private Transform _transform; //Field offset: 0x30
	[SerializeField]
	private Transform _scaleTransform; //Field offset: 0x38
	[EnumInfo(typeof(TurnAbility))]
	[SerializeField]
	private EnumStateElement<TurnAbility> _turnAbilityState; //Field offset: 0x40
	[Header("Animation")]
	[SerializeField]
	private ScaleTweenAnimation _tweenAnimation; //Field offset: 0x48
	[SerializeField]
	private TweenAnimation _showTweenAnimation; //Field offset: 0x50
	private float _scale; //Field offset: 0x58
	private float _onBorderScale; //Field offset: 0x5C
	private bool _onBorder; //Field offset: 0x60
	private float _alpha; //Field offset: 0x64
	[CompilerGenerated]
	private bool <IsShown>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private bool <IsEnabled>k__BackingField; //Field offset: 0x69

	public private MarkerHeightIndicatorView HeightIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsShown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private SpriteRenderer MarkerRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool OnBorder
	{
		 get { } //Length: 5
	}

	public MapMarkerView() { }

	private void Awake() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public MarkerHeightIndicatorView get_HeightIndicatorView() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public bool get_IsShown() { }

	[CompilerGenerated]
	public SpriteRenderer get_MarkerRenderer() { }

	public bool get_OnBorder() { }

	public float GetAlpha() { }

	public Vector2 GetSize() { }

	public void Hide(bool needAnim) { }

	[CompilerGenerated]
	private void set_HeightIndicatorView(MarkerHeightIndicatorView value) { }

	[CompilerGenerated]
	private void set_IsEnabled(bool value) { }

	[CompilerGenerated]
	private void set_IsShown(bool value) { }

	[CompilerGenerated]
	private void set_MarkerRenderer(SpriteRenderer value) { }

	public void SetAlpha(float alpha) { }

	public void SetEnableMarkerIcon(bool isEnabled) { }

	public void SetManualRotation(bool isManualRotation) { }

	public void SetOnBorder(bool onBorder) { }

	public void SetPosition(Vector3 position) { }

	public void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }

	public void SetRotation(float angleY, float angleX = 90) { }

	public void SetScale(float scale, float onBorderScale) { }

	public void SetSize(Vector2 size) { }

	public void SetSprite(Sprite sprite, Color color) { }

	public void SetSpriteSimple() { }

	public void SetSpriteSliced() { }

	public void Show(bool needAnim) { }

	public void StartPulsingAnimation() { }

	public void StopPulsingAnimation() { }

}

