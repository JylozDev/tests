namespace Framework.Core.Timer;

public class Timer : Awaiter<Unit>, ITimer, IAwaiter<Unit>, INotifyCompletion, ITimerInfo
{
	[Nullable(1)]
	private readonly Timers _timers; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <Time>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x38

	public override int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override long Time
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[NullableContext(1)]
	public Timer(Timers timers, long time, int index) { }

	[CompilerGenerated]
	public override int get_Index() { }

	[CompilerGenerated]
	public override long get_Time() { }

	public override void Stop() { }

}

