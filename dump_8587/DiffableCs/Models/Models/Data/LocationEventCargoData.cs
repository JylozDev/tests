namespace Models.Data;

public class LocationEventCargoData : CompositeData
{
	[CompilerGenerated]
	private readonly LocationEventCargoSpawnPointDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsActive>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsOpened>k__BackingField; //Field offset: 0x30

	public LocationEventCargoSpawnPointDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsOpened
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationEventCargoData(LocationEventCargoSpawnPointDescription description) { }

	[CompilerGenerated]
	public LocationEventCargoSpawnPointDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsActive() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsOpened() { }

}

