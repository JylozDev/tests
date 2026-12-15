namespace Models.References.Robber;

[BinarySerializable]
public class BecomeRobberConfig
{
	[CompilerGenerated]
	private readonly long <PreCastDurationTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <PostCastDurationTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <CastDurationTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <ProcessDurationTime>k__BackingField; //Field offset: 0x28

	public long CastDurationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PostCastDurationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PreCastDurationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ProcessDurationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BecomeRobberConfig(long preCastDurationTime, long postCastDurationTime, long castDurationTime) { }

	[CompilerGenerated]
	public long get_CastDurationTime() { }

	[CompilerGenerated]
	public long get_PostCastDurationTime() { }

	[CompilerGenerated]
	public long get_PreCastDurationTime() { }

	[CompilerGenerated]
	public long get_ProcessDurationTime() { }

}

