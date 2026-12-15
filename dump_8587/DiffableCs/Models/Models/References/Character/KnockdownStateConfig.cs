namespace Models.References.Character;

[BinarySerializable]
public class KnockdownStateConfig
{
	[CompilerGenerated]
	private readonly long <EnterStateDuration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <IdleStateDuration>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <LeaveStateDuration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <TotalDuration>k__BackingField; //Field offset: 0x28

	public long EnterStateDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long IdleStateDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long LeaveStateDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long TotalDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KnockdownStateConfig(long enterStateDuration, long idleStateDuration, long leaveStateDuration) { }

	[CompilerGenerated]
	public long get_EnterStateDuration() { }

	[CompilerGenerated]
	public long get_IdleStateDuration() { }

	[CompilerGenerated]
	public long get_LeaveStateDuration() { }

	[CompilerGenerated]
	public long get_TotalDuration() { }

}

