namespace ClientCore.Time;

public class StopwatchNow : INow, IDisposable
{
	private readonly DateTime _start; //Field offset: 0x10
	private readonly Stopwatch _watch; //Field offset: 0x18
	private readonly double _appStart; //Field offset: 0x20

	public override double Get
	{
		 get { } //Length: 116
	}

	public StopwatchNow() { }

	public override void Dispose() { }

	public override double get_Get() { }

}

