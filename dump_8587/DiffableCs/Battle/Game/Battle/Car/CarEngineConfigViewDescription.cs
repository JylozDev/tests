namespace Game.Battle.Car;

public class CarEngineConfigViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("RPM когда машина находится в проскальзовании или в воздухе, при этом водитель газует, ось X это время которое автомобиль находится в этом состоянии")]
	private AnimationCurve <SlippingRpmCurve>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("График добавочных оборотов ДВС при максимальной скорости")]
	private AnimationCurve <AdditiveRpmForMaxVelocityCurve>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("График добавочных оборотов ДВС при отсечке")]
	private AnimationCurve <CutoffAdditiveRpmCurve>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Максимальное значение оборотов двигателя")]
	private int <CutoffThreshold>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("График конвертации RPM по отношению к передаче")]
	private AnimationCurve[] <RpmByGearConvertCurve>k__BackingField; //Field offset: 0x30
	private List<Single>[] _fakeGearShiftsByRpm; //Field offset: 0x38
	private readonly List<Single> _fakeGearShiftsByMaxVelocity; //Field offset: 0x40

	public private AnimationCurve AdditiveRpmForMaxVelocityCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationCurve CutoffAdditiveRpmCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int CutoffThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private AnimationCurve[] RpmByGearConvertCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationCurve SlippingRpmCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CarEngineConfigViewDescription() { }

	private static void FillListWithFakeGearShiftsByCurve(List<Single> list, AnimationCurve curve) { }

	[CompilerGenerated]
	public AnimationCurve get_AdditiveRpmForMaxVelocityCurve() { }

	[CompilerGenerated]
	public AnimationCurve get_CutoffAdditiveRpmCurve() { }

	[CompilerGenerated]
	public int get_CutoffThreshold() { }

	[CompilerGenerated]
	public AnimationCurve[] get_RpmByGearConvertCurve() { }

	[CompilerGenerated]
	public AnimationCurve get_SlippingRpmCurve() { }

	public bool HasFakeGearShift(int gear, float fromRpm, float toRpm) { }

	public bool HasFakeGearShift(float fromTimePastFromMaxSpeed, float toTimePastFromMaxSpeed) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AdditiveRpmForMaxVelocityCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_CutoffAdditiveRpmCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_CutoffThreshold(int value) { }

	[CompilerGenerated]
	private void set_RpmByGearConvertCurve(AnimationCurve[] value) { }

	[CompilerGenerated]
	private void set_SlippingRpmCurve(AnimationCurve value) { }

}

