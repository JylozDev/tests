namespace Framework.Core.Timers;

[NullableContext(1)]
public interface ITimers
{

	public long Now
	{
		 get { } //Length: 0
	}

	public long get_Now() { }

	public ITimer StartTimer(long ts) { }

}

