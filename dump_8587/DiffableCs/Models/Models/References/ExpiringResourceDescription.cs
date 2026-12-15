namespace Models.References;

[BinarySerializable]
public class ExpiringResourceDescription
{
	[CompilerGenerated]
	private readonly long <BeginTs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <PeriodDuration>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <Cooldown>k__BackingField; //Field offset: 0x28

	public long BeginTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long Cooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long PeriodDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription(long beginTs, long periodDuration, int count, long cooldown) { }

	[CompilerGenerated]
	public long get_BeginTs() { }

	[CompilerGenerated]
	public long get_Cooldown() { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public long get_PeriodDuration() { }

	public int GetPeriodIndex(long ts) { }

	public long GetPeriodStartTs(int periodIndex) { }

}

