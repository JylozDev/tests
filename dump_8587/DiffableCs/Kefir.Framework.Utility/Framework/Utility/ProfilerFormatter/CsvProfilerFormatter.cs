namespace Framework.Utility.ProfilerFormatter;

[Nullable(0)]
[NullableContext(1)]
public class CsvProfilerFormatter : IProfilerFormatter
{
	private readonly AppInfo _appInfo; //Field offset: 0x10
	private readonly ITimeFormatter _timeFormatter; //Field offset: 0x18

	public CsvProfilerFormatter(AppInfo appInfo, ITimeFormatter timeFormatter) { }

	public override IMemoryOwner<Byte> Format(AppInfo appInfo, IProfilerEvent profilerEvent) { }

}

