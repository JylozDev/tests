namespace Framework.Utility.ProfilerFormatter;

[Nullable(0)]
[NullableContext(1)]
public class CustomProfilerFormatter : IProfilerFormatter
{
	private readonly string _format; //Field offset: 0x10
	private readonly ITimeFormatter _timeFormatter; //Field offset: 0x18

	public CustomProfilerFormatter(string format, ITimeFormatter timeFormatter) { }

	public override IMemoryOwner<Byte> Format(AppInfo appInfo, IProfilerEvent profilerEvent) { }

	private string Replace(string format) { }

}

