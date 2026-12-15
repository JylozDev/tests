namespace Game.Battle.Entities.Car;

public class VehicleAnimationView : MonoBehaviour
{
	[SerializeField]
	private Seat _seat0; //Field offset: 0x20
	[SerializeField]
	private Seat _seat1; //Field offset: 0x48
	[SerializeField]
	private Seat _seat2; //Field offset: 0x70
	[SerializeField]
	private Seat _seat3; //Field offset: 0x98
	[SerializeField]
	private Seat _seat4; //Field offset: 0xC0
	[SerializeField]
	private Seat _seat5; //Field offset: 0xE8
	[SerializeField]
	private Transform _steeringWheel; //Field offset: 0x110
	[SerializeField]
	private float _maxSteeringWheelAngle; //Field offset: 0x118
	[SerializeField]
	private bool _inverseAngle; //Field offset: 0x11C
	[CompilerGenerated]
	[SerializeField]
	private DriverSeat <DriverSeat>k__BackingField; //Field offset: 0x120
	private Vector3 _localEulerAngles; //Field offset: 0x140

	public private DriverSeat DriverSeat
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 35
	}

	public VehicleAnimationView() { }

	private void Awake() { }

	[CompilerGenerated]
	public DriverSeat get_DriverSeat() { }

	public Seat GetSeat(VehicleSeatSlotDescription slot) { }

	[CompilerGenerated]
	private void set_DriverSeat(DriverSeat value) { }

	public void SetSteeringWheelRelativeAngle(float angleT) { }

}

