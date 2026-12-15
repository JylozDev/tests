namespace Game.Battle.Cars;

public class BurnoutSmokeVfx : MonoBehaviour
{
	[IsReadOnly]
	private struct BurnoutKey : IEquatable<BurnoutKey>
	{
		[CompilerGenerated]
		private readonly CarWheelClientData <CarWheelClientData>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly BurnoutParticleSystem <BurnoutSystem>k__BackingField; //Field offset: 0x8

		public BurnoutParticleSystem BurnoutSystem
		{
			[CompilerGenerated]
			 get { } //Length: 21
		}

		public CarWheelClientData CarWheelClientData
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public BurnoutKey(CarWheelClientData carWheelClientData, BurnoutParticleSystem burnoutSystem) { }

		public override bool Equals(BurnoutKey other) { }

		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public BurnoutParticleSystem get_BurnoutSystem() { }

		[CompilerGenerated]
		public CarWheelClientData get_CarWheelClientData() { }

		public virtual int GetHashCode() { }

		public static bool op_Equality(BurnoutKey left, BurnoutKey right) { }

		public static bool op_Inequality(BurnoutKey left, BurnoutKey right) { }

	}

	internal struct BurnoutParticleSystem : IEquatable<BurnoutParticleSystem>
	{
		public ParticleSystem system; //Field offset: 0x0
		public int particlesPerSecond; //Field offset: 0x8
		public WheelTypeRule playOnWheel; //Field offset: 0xC
		public MovementTypeRule playOnDirection; //Field offset: 0x10

		public override bool Equals(BurnoutParticleSystem other) { }

		public virtual bool Equals(object obj) { }

		public virtual int GetHashCode() { }

	}

	internal enum MovementTypeRule : int
	{
		Both = 0,
		Back = 1,
		Forward = 2,
	}

	internal enum WheelTypeRule : int
	{
		Both = 0,
		Back = 1,
		Forward = 2,
	}

	[SerializeField]
	private AnimationCurve velocityAffectionOnAlpha; //Field offset: 0x20
	[SerializeField]
	private List<BurnoutParticleSystem> burnoutSystems; //Field offset: 0x28
	private readonly Dictionary<BurnoutKey, Transform> _activeBurnoutSystems; //Field offset: 0x30
	private readonly Dictionary<BurnoutKey, Single> _emissionCounters; //Field offset: 0x38
	private Color32 _startColor; //Field offset: 0x40

	public BurnoutSmokeVfx() { }

	public void ChangeSmokeThickness(float currentVelocity) { }

	private static bool IsValidBurnoutSystem(BurnoutParticleSystem system, CarWheelClientData carWheelClientData) { }

	private void OnDisable() { }

	public void PlayVfx(CarWheelClientData carWheelClientData, int lightProbesGraphicsBufferId, Transform wheelTransform) { }

	public void StopVfx(CarWheelClientData carWheelClientData) { }

	private void Update() { }

}

