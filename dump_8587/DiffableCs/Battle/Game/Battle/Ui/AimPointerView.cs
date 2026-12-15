namespace Game.Battle.Ui;

public class AimPointerView : MonoBehaviour
{
	private const float _eps = 0,0001; //Field offset: 0x0
	[SerializeField]
	private CanvasGroup _indicatorCanvas; //Field offset: 0x20
	[SerializeField]
	private StateGroup _impactBodyPartStateGroup; //Field offset: 0x28
	[SerializeField]
	private RectTransform _impactIndicatorTransform; //Field offset: 0x30
	[SerializeField]
	private StateGroup _armorStateGroup; //Field offset: 0x38
	[SerializeField]
	private AimImpactTween aimImpactTweenTransform; //Field offset: 0x40
	[SerializeField]
	private AlphaCanvasGroupTweenAnimation impactTweenAlpha; //Field offset: 0x48
	[SerializeField]
	private GameObject _point; //Field offset: 0x50
	[SerializeField]
	private AimPointerImpactJitterView _impactJitter; //Field offset: 0x58
	[SerializeField]
	private TweenGroup _killAnimation; //Field offset: 0x60
	[SerializeField]
	private float _minRotationOffset; //Field offset: 0x68
	[SerializeField]
	private float _maxRotationOffset; //Field offset: 0x6C
	[SerializeField]
	private float _minScaleMultiplier; //Field offset: 0x70
	[SerializeField]
	private float _maxScaleMultiplier; //Field offset: 0x74
	[SerializeField]
	private Image _pointImage; //Field offset: 0x78
	[SerializeField]
	private float _shotPointKickMultiplier; //Field offset: 0x80
	[SerializeField]
	private float _shotPointReturnDuration; //Field offset: 0x84
	[SerializeField]
	private AimTargetColorViewDescription _aimTargetColorViewDescription; //Field offset: 0x88
	[SerializeField]
	public float dispersionZeroPivotImpact; //Field offset: 0x90
	[SerializeField]
	public float dispersionFactorImpact; //Field offset: 0x94
	[SerializeField]
	public IndicatorTransformsView[] indicatorTransformsViews; //Field offset: 0x98
	[SerializeField]
	private StateGroup _stateGroupAimType; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private float <ArmorVisibleTime>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private AimPointerIconView <IconView>k__BackingField; //Field offset: 0xB0
	private bool _isArmorAnimPlay; //Field offset: 0xB8
	private bool _isArmorVisible; //Field offset: 0xB9
	private RectTransform _pointTransform; //Field offset: 0xC0
	private Vector2 _pointOriginalAnchoredPosition; //Field offset: 0xC8
	private Vector2 _shotPointKickOffset; //Field offset: 0xD0
	private Vector2 _shotPointKickVelocity; //Field offset: 0xD8

	public private float ArmorVisibleTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private AimPointerIconView IconView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public AimPointerView() { }

	private void ApplyShotPointOffset(Vector2 offset) { }

	private void Awake() { }

	[CompilerGenerated]
	public float get_ArmorVisibleTime() { }

	[CompilerGenerated]
	public AimPointerIconView get_IconView() { }

	public void Hit(bool isHead, bool isArmor, float spread) { }

	public void HitPoint(float shotSpreadOffsetX, float shotSpreadOffsetY) { }

	private void OnDisable() { }

	public void PlayKillAnim() { }

	private void ResetShotPointKick() { }

	[CompilerGenerated]
	private void set_ArmorVisibleTime(float value) { }

	[CompilerGenerated]
	private void set_IconView(AimPointerIconView value) { }

	public void SetDispersion(int aimIndex, float dispersion) { }

	public void SetIndicatorsColor(int aimIndex, DangerousLevel dangerousLevel) { }

	public void SetPointColor(DangerousLevel dangerousLevel) { }

	public void SetVisible(bool isVisiblePoint, bool isVisibleIndicator) { }

	public void StopKillAnim() { }

	public void SwitchAimType(int aimIndex) { }

	public void UpdateShotPointKick() { }

}

