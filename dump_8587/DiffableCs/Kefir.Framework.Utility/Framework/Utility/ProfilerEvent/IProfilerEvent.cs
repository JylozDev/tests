namespace Framework.Utility.ProfilerEvent;

[NullableContext(1)]
public interface IProfilerEvent
{

	public double ElapsedMilliseconds
	{
		 get { } //Length: 0
	}

	public string Label
	{
		 get { } //Length: 0
	}

	public string Source
	{
		 get { } //Length: 0
	}

	public double get_ElapsedMilliseconds() { }

	public string get_Label() { }

	public string get_Source() { }

}

