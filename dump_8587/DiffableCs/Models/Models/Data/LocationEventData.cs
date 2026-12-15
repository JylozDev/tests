namespace Models.Data;

public class LocationEventData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<LocationEventDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <StartTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<LocationEventCargoSpawnPointDescription> <LocationEventCargo>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <LocationEventContainerEntity>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<LocationEventDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<LocationEventCargoSpawnPointDescription> LocationEventCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> LocationEventContainerEntity
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationEventData(LocationDescription location) { }

	[CompilerGenerated]
	public IPrimitiveData<LocationEventDescription> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<LocationEventCargoSpawnPointDescription> get_LocationEventCargo() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_LocationEventContainerEntity() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_StartTs() { }

}

