namespace Models.References.Car;

[BinarySerializable]
public class CarStuckSurfaceConfig
{
	[CompilerGenerated]
	private readonly float <LinearVelocityDamping>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <AngularVelocityDamping>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <StuckLinearVelocity>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <SqrStuckLinearVelocity>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly byte <StuckSurfaceType>k__BackingField; //Field offset: 0x20

	public float AngularVelocityDamping
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float LinearVelocityDamping
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SqrStuckLinearVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float StuckLinearVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public byte StuckSurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarStuckSurfaceConfig(float linearVelocityDamping, float angularVelocityDamping, float stuckLinearVelocity, byte stuckSurfaceType) { }

	[CompilerGenerated]
	public float get_AngularVelocityDamping() { }

	[CompilerGenerated]
	public float get_LinearVelocityDamping() { }

	[CompilerGenerated]
	public float get_SqrStuckLinearVelocity() { }

	[CompilerGenerated]
	public float get_StuckLinearVelocity() { }

	[CompilerGenerated]
	public byte get_StuckSurfaceType() { }

	public bool IsStuckSurfaceType(byte surfaceType) { }

}

