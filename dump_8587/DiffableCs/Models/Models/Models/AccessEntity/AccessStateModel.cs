namespace Models.Models.AccessEntity;

public class AccessStateModel
{
	private readonly IPrimitiveData<Int64> _accessGrantEndTs; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isAccessGranted; //Field offset: 0x18

	public long AccessGrantedTs
	{
		 get { } //Length: 70
	}

	public bool HasAccess
	{
		 get { } //Length: 70
	}

	public bool IsGettingAccess
	{
		 get { } //Length: 127
	}

	public bool IsIdle
	{
		 get { } //Length: 181
	}

	public AccessStateModel(IPrimitiveData<Int64> accessGrantEndTs, IPrimitiveData<Boolean> isAccessGranted) { }

	public long get_AccessGrantedTs() { }

	public bool get_HasAccess() { }

	public bool get_IsGettingAccess() { }

	public bool get_IsIdle() { }

	public void Reset() { }

	public void SetAccessGranted() { }

	public void StartAccessGetting(long endTs) { }

}

