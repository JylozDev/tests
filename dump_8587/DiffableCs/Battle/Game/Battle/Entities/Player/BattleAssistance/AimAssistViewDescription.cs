namespace Game.Battle.Entities.Player.BattleAssistance;

public class AimAssistViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[Header("General")]
	[SerializeField]
	private bool <IsAlwaysActive>k__BackingField; //Field offset: 0x18
	[Header("Cancellation By Input")]
	[SerializeField]
	private float _cancellationInputMagnitude; //Field offset: 0x1C
	[Range(0, 180)]
	[SerializeField]
	private float _cancellationAngleDegrees; //Field offset: 0x20
	[Range(0, 180)]
	[SerializeField]
	private float _recoilCompensationAngleDegrees; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private float <ReactivationDelay>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float <CancellationInputSqrMagnitude>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private float <CancellationAngleCosinus>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <RecoilCompensationAngleCosinus>k__BackingField; //Field offset: 0x34

	public private float CancellationAngleCosinus
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CancellationInputSqrMagnitude
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool IsAlwaysActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float ReactivationDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float RecoilCompensationAngleCosinus
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public AimAssistViewDescription() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__26_0() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__26_1() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__26_2() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__26_3() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__26_4() { }

	[CompilerGenerated]
	public float get_CancellationAngleCosinus() { }

	[CompilerGenerated]
	public float get_CancellationInputSqrMagnitude() { }

	[CompilerGenerated]
	public bool get_IsAlwaysActive() { }

	[CompilerGenerated]
	public float get_ReactivationDelay() { }

	[CompilerGenerated]
	public float get_RecoilCompensationAngleCosinus() { }

	[Conditional("DEVELOP")]
	public void GetCurrentValuesCheatsOnly(List<Func`1<Object>> values) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CancellationAngleCosinus(float value) { }

	[CompilerGenerated]
	private void set_CancellationInputSqrMagnitude(float value) { }

	[CompilerGenerated]
	private void set_IsAlwaysActive(bool value) { }

	[CompilerGenerated]
	private void set_ReactivationDelay(float value) { }

	[CompilerGenerated]
	private void set_RecoilCompensationAngleCosinus(float value) { }

	[Conditional("DEVELOP")]
	public void UpdateParametersCheatsOnly(bool alwaysActive, float reactivationDelay, float cancellationInputMagnitude, float cancellationAngleDegrees, float recoilCompensationAngleDegrees) { }

}

