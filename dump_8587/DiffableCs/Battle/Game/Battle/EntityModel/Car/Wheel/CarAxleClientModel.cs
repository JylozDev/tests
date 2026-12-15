namespace Game.Battle.EntityModel.Car.Wheel;

public class CarAxleClientModel : VehicleAxleClientModel
{
	[CompilerGenerated]
	private Vector3 <LeftLinkPosition>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Vector3 <RightLinkPosition>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private Vector3 <LeftWheelPosition>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Vector3 <RightWheelPosition>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private Quaternion <BaseOrientation>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Quaternion <SteeringOrientation>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Quaternion <RollOrientation>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Quaternion <LeftCamberOrientation>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Quaternion <RightCamberOrientation>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Vector3 <WorldWheelForward>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <Blocked>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private bool <Slipping>k__BackingField; //Field offset: 0xB5
	[CompilerGenerated]
	private bool <InAir>k__BackingField; //Field offset: 0xB6
	[CompilerGenerated]
	private long <SlipTs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private float <Rpm>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private float <WheelLastAngularVelocity>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	private float <WheelRollAccumulator>k__BackingField; //Field offset: 0xC8

	public Quaternion BaseOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Blocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool InAir
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Quaternion LeftCamberOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Vector3 LeftLinkPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Vector3 LeftWheelPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Quaternion RightCamberOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Vector3 RightLinkPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Vector3 RightWheelPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Quaternion RollOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float Rpm
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public bool Slipping
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public long SlipTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Quaternion SteeringOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float WheelLastAngularVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public float WheelRollAccumulator
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public Vector3 WorldWheelForward
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public CarAxleClientModel() { }

	[CompilerGenerated]
	public Quaternion get_BaseOrientation() { }

	[CompilerGenerated]
	public bool get_Blocked() { }

	[CompilerGenerated]
	public bool get_InAir() { }

	[CompilerGenerated]
	public Quaternion get_LeftCamberOrientation() { }

	[CompilerGenerated]
	public Vector3 get_LeftLinkPosition() { }

	[CompilerGenerated]
	public Vector3 get_LeftWheelPosition() { }

	[CompilerGenerated]
	public Quaternion get_RightCamberOrientation() { }

	[CompilerGenerated]
	public Vector3 get_RightLinkPosition() { }

	[CompilerGenerated]
	public Vector3 get_RightWheelPosition() { }

	[CompilerGenerated]
	public Quaternion get_RollOrientation() { }

	[CompilerGenerated]
	public float get_Rpm() { }

	[CompilerGenerated]
	public bool get_Slipping() { }

	[CompilerGenerated]
	public long get_SlipTs() { }

	[CompilerGenerated]
	public Quaternion get_SteeringOrientation() { }

	[CompilerGenerated]
	public float get_WheelLastAngularVelocity() { }

	[CompilerGenerated]
	public float get_WheelRollAccumulator() { }

	[CompilerGenerated]
	public Vector3 get_WorldWheelForward() { }

	[CompilerGenerated]
	public void set_BaseOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Blocked(bool value) { }

	[CompilerGenerated]
	public void set_InAir(bool value) { }

	[CompilerGenerated]
	public void set_LeftCamberOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_LeftLinkPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_LeftWheelPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_RightCamberOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_RightLinkPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_RightWheelPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_RollOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Rpm(float value) { }

	[CompilerGenerated]
	public void set_Slipping(bool value) { }

	[CompilerGenerated]
	public void set_SlipTs(long value) { }

	[CompilerGenerated]
	public void set_SteeringOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_WheelLastAngularVelocity(float value) { }

	[CompilerGenerated]
	public void set_WheelRollAccumulator(float value) { }

	[CompilerGenerated]
	public void set_WorldWheelForward(Vector3 value) { }

}

