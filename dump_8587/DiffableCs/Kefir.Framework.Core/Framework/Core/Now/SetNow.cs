namespace Framework.Core.Now;

public class SetNow : ISetNow, INow
{
	private long _time; //Field offset: 0x10

	public override double Get
	{
		 get { } //Length: 10
	}

	public SetNow() { }

	public override double get_Get() { }

	public override void Set(long time) { }

}

