namespace Models.Models.LaunderingRules;

[IsReadOnly]
public struct LaunderingState
{
	[CompilerGenerated]
	private readonly int <DirtyAmount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <CleanAmount>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly long <LastTickTs>k__BackingField; //Field offset: 0x8

	public int CleanAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int DirtyAmount
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public long LastTickTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LaunderingState(int dirtyAmount, int cleanAmount, long lastTickTs) { }

	[CompilerGenerated]
	public int get_CleanAmount() { }

	[CompilerGenerated]
	public int get_DirtyAmount() { }

	[CompilerGenerated]
	public long get_LastTickTs() { }

}

