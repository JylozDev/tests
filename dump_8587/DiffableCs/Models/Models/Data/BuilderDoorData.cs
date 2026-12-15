namespace Models.Data;

public class BuilderDoorData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<DoorStateDescription> <State>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastStateChangeTs>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int64> LastStateChangeTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<DoorStateDescription> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderDoorData(DatabaseDoorData data) { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastStateChangeTs() { }

	[CompilerGenerated]
	public IPrimitiveData<DoorStateDescription> get_State() { }

}

