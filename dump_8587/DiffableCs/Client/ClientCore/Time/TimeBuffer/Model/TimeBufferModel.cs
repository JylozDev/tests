namespace ClientCore.Time.TimeBuffer.Model;

public class TimeBufferModel : ITimeBufferModel
{
	private readonly long _startBufferSize; //Field offset: 0x10
	private readonly IAverageValue _times; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <TargetTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <Step>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <MinBufferSize>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <MaxBufferSize>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private long <BufferSize>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private long <RecalcTs>k__BackingField; //Field offset: 0x48

	public override float AverageTime
	{
		 get { } //Length: 93
	}

	public override long BufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public override long MaxBufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override long MinBufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override long RecalcTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public override long Step
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override long TargetTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeBufferModel(INow now, long targetTime, long minBufferSize, long maxBufferSize, long step, long startBufferSize, long recalcPeriod) { }

	public override void AddTime(int time) { }

	public override float get_AverageTime() { }

	[CompilerGenerated]
	public override long get_BufferSize() { }

	[CompilerGenerated]
	public override long get_MaxBufferSize() { }

	[CompilerGenerated]
	public override long get_MinBufferSize() { }

	[CompilerGenerated]
	public override long get_RecalcTs() { }

	[CompilerGenerated]
	public override long get_Step() { }

	[CompilerGenerated]
	public override long get_TargetTime() { }

	public override float GetDeviation(float averageTime) { }

	public override void Reset() { }

	[CompilerGenerated]
	public override void set_BufferSize(long value) { }

	[CompilerGenerated]
	public override void set_RecalcTs(long value) { }

	public override bool TryGetAverageTime(out float averageTime) { }

}

