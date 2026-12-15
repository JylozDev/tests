namespace Models.Data.SettingsOverride.Cars;

public class CarSteeringSettingsOverrideData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DataVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Byte[]> <MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <MaxSteeringAngle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Byte[]> <SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <SteeringAngleChangeSpeed>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<Int32> DataVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> MaxSteeringAngle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Byte[]> MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> SteeringAngleChangeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Byte[]> SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarSteeringSettingsOverrideData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DataVersion() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_MaxSteeringAngle() { }

	[CompilerGenerated]
	public IPrimitiveData<Byte[]> get_MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_SteeringAngleChangeSpeed() { }

	[CompilerGenerated]
	public IPrimitiveData<Byte[]> get_SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve() { }

}

