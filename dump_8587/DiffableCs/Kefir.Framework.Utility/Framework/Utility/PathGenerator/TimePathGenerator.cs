namespace Framework.Utility.PathGenerator;

[Nullable(0)]
[NullableContext(1)]
public class TimePathGenerator : IPathGenerator
{
	private readonly string _format; //Field offset: 0x10
	private readonly ITimeFormatter _dateFormatter; //Field offset: 0x18
	private readonly ITimeFormatter _tsFormatter; //Field offset: 0x20

	public TimePathGenerator(string format, ITimeFormatter dateFormatter, ITimeFormatter tsFormatter) { }

	public override string Generate() { }

	private string Replace(string format) { }

}

