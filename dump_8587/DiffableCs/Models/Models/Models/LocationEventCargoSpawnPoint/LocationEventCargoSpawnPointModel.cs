namespace Models.Models.LocationEventCargoSpawnPoint;

public class LocationEventCargoSpawnPointModel
{
	private readonly IPrimitiveData<Boolean> _isActive; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isOpened; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocationEventCargoSpawnPointDescription <Description>k__BackingField; //Field offset: 0x20

	public LocationEventCargoSpawnPointDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsActive
	{
		 get { } //Length: 70
	}

	public bool IsOpened
	{
		 get { } //Length: 70
	}

	public LocationEventCargoSpawnPointModel(LocationEventCargoData data) { }

	[CompilerGenerated]
	public LocationEventCargoSpawnPointDescription get_Description() { }

	public bool get_IsActive() { }

	public bool get_IsOpened() { }

	public void Reset() { }

	public void SetActive() { }

	public void Take() { }

}

