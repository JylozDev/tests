namespace Models.References.Car;

[BinarySerializable]
public class CarSteeringDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <MaxSteeringAngle>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Curve <MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <SteeringAngleChangeSpeed>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Curve <SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve>k__BackingField; //Field offset: 0x38

	public float MaxSteeringAngle
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Curve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SteeringAngleChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Curve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarSteeringDescription(string id, int index, float maxSteeringAngle, Curve maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed, Curve steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve) { }

	[CompilerGenerated]
	public float get_MaxSteeringAngle() { }

	[CompilerGenerated]
	public Curve get_MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve() { }

	[CompilerGenerated]
	public float get_SteeringAngleChangeSpeed() { }

	[CompilerGenerated]
	public Curve get_SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve() { }

}

