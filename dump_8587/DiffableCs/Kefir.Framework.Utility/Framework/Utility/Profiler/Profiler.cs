namespace Framework.Utility.Profiler;

[Nullable(0)]
[NullableContext(1)]
public class Profiler : IProfiler
{
	private readonly ProfilerContext _context; //Field offset: 0x10
	private readonly string _source; //Field offset: 0x18

	public Profiler(ProfilerContext context, string source) { }

	public override IDisposable Start(string label) { }

}

