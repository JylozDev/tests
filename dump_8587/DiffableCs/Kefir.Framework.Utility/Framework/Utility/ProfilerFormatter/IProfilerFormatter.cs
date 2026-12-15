namespace Framework.Utility.ProfilerFormatter;

[NullableContext(1)]
public interface IProfilerFormatter
{

	public IMemoryOwner<Byte> Format(AppInfo appInfo, IProfilerEvent profilerEvent) { }

}

