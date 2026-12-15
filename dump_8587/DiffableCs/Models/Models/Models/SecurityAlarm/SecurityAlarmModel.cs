namespace Models.Models.SecurityAlarm;

public class SecurityAlarmModel
{
	private readonly IPrimitiveData<Int64> _alarmTs; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isAlarm; //Field offset: 0x18
	private readonly IPrimitiveData<Boolean> _isHacked; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocationSecurityAlarmDescription <Description>k__BackingField; //Field offset: 0x28

	public long AlarmTs
	{
		 get { } //Length: 70
		 set { } //Length: 88
	}

	public LocationSecurityAlarmDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsAlarm
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsAlarmReadyToActivate
	{
		 get { } //Length: 272
	}

	public bool IsHacked
	{
		 get { } //Length: 73
	}

	public SecurityAlarmModel(LocationSecurityAlarmDescription locationSecurityAlarmDescription, IPrimitiveData<Int64> alarmTs, IPrimitiveData<Boolean> isAlarm, IPrimitiveData<Boolean> isHacked) { }

	public long get_AlarmTs() { }

	[CompilerGenerated]
	public LocationSecurityAlarmDescription get_Description() { }

	public bool get_IsAlarm() { }

	public bool get_IsAlarmReadyToActivate() { }

	public bool get_IsHacked() { }

	public void Reset() { }

	public void set_AlarmTs(long value) { }

	public void set_IsAlarm(bool value) { }

}

