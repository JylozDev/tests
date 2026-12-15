namespace Models.References.Car.Collision;

[BinarySerializable]
public class CarVsCarBonnetToTrunkCollisionConfig
{
	[CompilerGenerated]
	private readonly float <DirectionLimit>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <TurnWheelsMinSpeedSum>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <TurnWheelsMinContactSpeed>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <TurnWheelsDuration>k__BackingField; //Field offset: 0x20

	public float DirectionLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long TurnWheelsDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float TurnWheelsMinContactSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float TurnWheelsMinSpeedSum
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarVsCarBonnetToTrunkCollisionConfig(float directionLimit, float turnWheelsMinSpeedSum, float turnWheelsMinContactSpeed, long turnWheelsDuration) { }

	[CompilerGenerated]
	public float get_DirectionLimit() { }

	[CompilerGenerated]
	public long get_TurnWheelsDuration() { }

	[CompilerGenerated]
	public float get_TurnWheelsMinContactSpeed() { }

	[CompilerGenerated]
	public float get_TurnWheelsMinSpeedSum() { }

}

