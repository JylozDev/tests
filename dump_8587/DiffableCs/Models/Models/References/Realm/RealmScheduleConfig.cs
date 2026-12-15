namespace Models.References.Realm;

[BinarySerializable]
public class RealmScheduleConfig
{
	[CompilerGenerated]
	private readonly Int64[] <TimesSinceWeekStart>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <MissedRealmCreateMaxDelay>k__BackingField; //Field offset: 0x18

	public bool HasTimes
	{
		 get { } //Length: 30
	}

	public long MissedRealmCreateMaxDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Int64[] TimesSinceWeekStart
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmScheduleConfig(Int64[] timesSinceWeekStart, long missedRealmCreateMaxDelay) { }

	public bool get_HasTimes() { }

	[CompilerGenerated]
	public long get_MissedRealmCreateMaxDelay() { }

	[CompilerGenerated]
	public Int64[] get_TimesSinceWeekStart() { }

}

