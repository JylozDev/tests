namespace Framework.Core.Now;

public class RealNow : INow
{
	private readonly DateTime _start; //Field offset: 0x10

	public override double Get
	{
		 get { } //Length: 154
	}

	public RealNow() { }

	public override double get_Get() { }

}

