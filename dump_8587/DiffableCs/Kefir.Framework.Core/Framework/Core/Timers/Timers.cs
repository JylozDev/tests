namespace Framework.Core.Timers;

[Nullable(0)]
[NullableContext(1)]
public class Timers : IUpdateTimers, ITimers
{
	private readonly SortedSet<Timer> _timers; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private int _index; //Field offset: 0x20

	public override long Now
	{
		 get { } //Length: 76
	}

	public Timers(INow now) { }

	public override long get_Now() { }

	public override ITimer StartTimer(long ts) { }

	public void Stop(Timer timer) { }

	public override void Update() { }

}

