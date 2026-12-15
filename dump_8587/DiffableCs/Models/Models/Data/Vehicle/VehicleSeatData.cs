namespace Models.Data.Vehicle;

public class VehicleSeatData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <Occupied>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <EntityId>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int32> EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> Occupied
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSeatData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_EntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_Occupied() { }

}

