namespace Framework.Ecs.Tick;

public class Tick : ITick
{
	private long _elapsedTime; //Field offset: 0x10
	private long _ts; //Field offset: 0x18
	private long _tickIndex; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <Period>k__BackingField; //Field offset: 0x28

	public override long ElapsedTime
	{
		 get { } //Length: 5
	}

	public override long Period
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override long TickIndex
	{
		 get { } //Length: 5
	}

	public override long Ts
	{
		 get { } //Length: 5
	}

	public Tick(long ts, long tickIndex, long period) { }

	public override long get_ElapsedTime() { }

	[CompilerGenerated]
	public override long get_Period() { }

	public override long get_TickIndex() { }

	public override long get_Ts() { }

	public void Inc() { }

}

