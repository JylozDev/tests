namespace Models.Data;

public class CharacterSpawnedVehicleData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<CarDescription> <Car>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<HelicopterDescription> <Helicopter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRented>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<CarDescription> Car
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<HelicopterDescription> Helicopter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsRented
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterSpawnedVehicleData() { }

	[CompilerGenerated]
	public IPrimitiveData<CarDescription> get_Car() { }

	[CompilerGenerated]
	public IPrimitiveData<HelicopterDescription> get_Helicopter() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRented() { }

}

