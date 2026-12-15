namespace UI;

public class HealthBarView : BaseHealthBarView
{
	internal enum HealthState : int
	{
		Negative = 0,
		Normal = 1,
	}

	[SerializeField]
	private PaletteColor _normalPaletteColor; //Field offset: 0x40
	[SerializeField]
	private PaletteColor _increasePaletteColor; //Field offset: 0x48
	[SerializeField]
	private PaletteColor _decreasePaletteColor; //Field offset: 0x50
	[SerializeField]
	private PaletteColor _negativePaletteColor; //Field offset: 0x58
	[SerializeField]
	private TwoBarsView _bars; //Field offset: 0x60
	[SerializeField]
	private BarView _regenBar; //Field offset: 0x68
	[SerializeField]
	private Animation _lowHpAnim; //Field offset: 0x70
	[SerializeField]
	private RectTransform _borderHolder; //Field offset: 0x78
	[SerializeField]
	private GameObject _border; //Field offset: 0x80
	private AnimationState _animState; //Field offset: 0x88
	private float _initSpeed; //Field offset: 0x90
	private bool _wasInit; //Field offset: 0x94
	private float _regenValue; //Field offset: 0x98
	private HealthState _healthState; //Field offset: 0x9C

	public HealthBarView() { }

	protected virtual void ApplyColor(bool isIncrease) { }

	private void Awake() { }

	private void InitOnce() { }

	public void SetHpState(HealthState healthState) { }

	public void SetLowHpAnim(bool value) { }

	public void SetRegenAmount(float regenValue) { }

	protected virtual void SetValue(float current, float target) { }

}

