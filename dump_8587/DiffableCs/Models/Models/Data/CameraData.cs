namespace Models.Data;

public class CameraData : CompositeData
{
	private readonly IPrimitiveData<Int32> _progress; //Field offset: 0x20
	private readonly IPrimitiveData<Boolean> _isBroken; //Field offset: 0x28
	private readonly IPrimitiveData<Int64> _alarmTs; //Field offset: 0x30

	public IPrimitiveData<Int64> AlarmTs
	{
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsBroken
	{
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Progress
	{
		 get { } //Length: 5
	}

	public CameraData() { }

	public IPrimitiveData<Int64> get_AlarmTs() { }

	public IPrimitiveData<Boolean> get_IsBroken() { }

	public IPrimitiveData<Int32> get_Progress() { }

}

