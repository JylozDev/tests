namespace Models.Models.LocationSafeDoor;

public class LocationSafeDoorModel
{
	private readonly IPrimitiveData<Boolean> _isSafeDoorUnlockInProcessData; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isSafeDoorUnlockedData; //Field offset: 0x18

	public bool IsUnlocked
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsUnlockInProcess
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public LocationSafeDoorModel(IPrimitiveData<Boolean> isSafeDoorUnlockInProcessData, IPrimitiveData<Boolean> isSafeDoorUnlockedData) { }

	public bool get_IsUnlocked() { }

	public bool get_IsUnlockInProcess() { }

	public void set_IsUnlocked(bool value) { }

	public void set_IsUnlockInProcess(bool value) { }

}

