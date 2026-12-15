namespace Models.Data.Car;

public class CarSteeringData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <Angle>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ForceSteeringToLeft>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ForceSteeringEndTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Single> Angle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ForceSteeringEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> ForceSteeringToLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarSteeringData() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_Angle() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ForceSteeringEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ForceSteeringToLeft() { }

}

