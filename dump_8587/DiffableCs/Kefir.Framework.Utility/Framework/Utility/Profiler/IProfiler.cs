namespace Framework.Utility.Profiler;

[NullableContext(1)]
public interface IProfiler
{

	public IDisposable Start(string label) { }

}

