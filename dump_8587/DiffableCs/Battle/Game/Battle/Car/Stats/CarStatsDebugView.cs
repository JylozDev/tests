namespace Game.Battle.Car.Stats;

public class CarStatsDebugView : MonoBehaviour
{
	private class CarDataContext
	{
		public Vector3 DeadReckoningCenterOfMassWorldPosition; //Field offset: 0x10
		public Quaternion DeadReckoningCenterOfMassWorldOrientation; //Field offset: 0x1C
		public Vector3 DeadReckoningPivotWorldPosition; //Field offset: 0x2C
		public Quaternion DeadReckoningPivotWorldOrientation; //Field offset: 0x38
		public Vector3 DeadReckoningBasisX; //Field offset: 0x48
		public Vector3 DeadReckoningBasisY; //Field offset: 0x54
		public Vector3 DeadReckoningBasisZ; //Field offset: 0x60
		public float LinearVelocityAlongZ; //Field offset: 0x6C
		public float LinearVelocityAlongZKH; //Field offset: 0x70
		public float LinearVelocityMagnitude; //Field offset: 0x74
		public float AngularVelocityMagnitude; //Field offset: 0x78
		[CompilerGenerated]
		private readonly WheelDataContext <FlWheel>k__BackingField; //Field offset: 0x80
		[CompilerGenerated]
		private readonly WheelDataContext <FrWheel>k__BackingField; //Field offset: 0x88
		[CompilerGenerated]
		private readonly WheelDataContext <BlWheel>k__BackingField; //Field offset: 0x90
		[CompilerGenerated]
		private readonly WheelDataContext <BrWheel>k__BackingField; //Field offset: 0x98

		public WheelDataContext BlWheel
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public WheelDataContext BrWheel
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public WheelDataContext FlWheel
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public WheelDataContext FrWheel
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public CarDataContext() { }

		[CompilerGenerated]
		public WheelDataContext get_BlWheel() { }

		[CompilerGenerated]
		public WheelDataContext get_BrWheel() { }

		[CompilerGenerated]
		public WheelDataContext get_FlWheel() { }

		[CompilerGenerated]
		public WheelDataContext get_FrWheel() { }

	}

	private class WheelDataContext
	{
		public Vector3 DeadReckoningWorldPosition; //Field offset: 0x10
		public Vector3 LinkWorldDirection; //Field offset: 0x1C
		public Quaternion LinkWorldDirectionOrientation; //Field offset: 0x28

		public WheelDataContext() { }

	}

	private const int _curveDrawIterations = 100; //Field offset: 0x0
	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x20
	[SerializeField]
	private CarViewDescriptions _carViewDescriptions; //Field offset: 0x28
	[DebugGUIPrint]
	public float CarForwardVelocityInMS; //Field offset: 0x30
	[DebugGUIPrint]
	public float CarForwardVelocityInKH; //Field offset: 0x34
	[DebugGUIPrint]
	public float CarLinearVelocityMagnitude; //Field offset: 0x38
	[DebugGUIPrint]
	public float CarAngularVelocityMagnitude; //Field offset: 0x3C
	private CarEntityModel _carEntityModel; //Field offset: 0x40
	private TimeModel _timeModel; //Field offset: 0x48
	private readonly Dictionary<ICarWheelModel, WheelDataContext> _modelToContext; //Field offset: 0x50
	private bool _isEnabled; //Field offset: 0x58
	private CarStatsWheelsDebugTextType _wheelsDebugTextType; //Field offset: 0x5C
	private bool _wheelsDebugTextDrawOnWheelsToggle; //Field offset: 0x60
	private CarStatsWheelsDebugDrawType _wheelsDebugDrawType; //Field offset: 0x64
	private readonly CarDataContext _carDataContext; //Field offset: 0x68
	private readonly Vector3[] _curveLine; //Field offset: 0x70

	public CarStatsDebugView() { }

	public void SetCar(CarEntityModel carEntityModel) { }

	public void SetEnabled(bool value) { }

	public void SetTime(TimeModel timeModel) { }

	public void SetWheelsDebugDrawType(CarStatsWheelsDebugDrawType wheelsDebugDrawType) { }

	public void SetWheelsDebugTextDrawOnWheelsToggle(bool value) { }

	public void SetWheelsDebugTextType(CarStatsWheelsDebugTextType wheelsDebugTextType) { }

	private void Start() { }

}

