namespace Game.Battle.Markers.Components;

public sealed class ProgressStepsComponent
{
	[CompilerGenerated]
	private long <EndTs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Step>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MaxSteps>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly long <PerStepTs>k__BackingField; //Field offset: 0x20

	public long EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public int MaxSteps
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long PerStepTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Step
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProgressStepsComponent(long endTs, int currentStep, int maxSteps, long perStepTs) { }

	[CompilerGenerated]
	public long get_EndTs() { }

	[CompilerGenerated]
	public int get_MaxSteps() { }

	[CompilerGenerated]
	public long get_PerStepTs() { }

	[CompilerGenerated]
	public int get_Step() { }

	[CompilerGenerated]
	public void set_EndTs(long value) { }

	[CompilerGenerated]
	public void set_Step(int value) { }

}

