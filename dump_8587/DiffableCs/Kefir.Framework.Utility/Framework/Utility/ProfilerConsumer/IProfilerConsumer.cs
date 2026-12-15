namespace Framework.Utility.ProfilerConsumer;

[NullableContext(1)]
public interface IProfilerConsumer
{

	public void Consume(IProfilerEvent profilerEvent) { }

}

