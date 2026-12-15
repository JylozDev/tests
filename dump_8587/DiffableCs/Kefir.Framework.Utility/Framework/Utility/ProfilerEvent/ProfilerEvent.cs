namespace Framework.Utility.ProfilerEvent;

[Nullable(0)]
[NullableContext(1)]
public class ProfilerEvent : IProfilerEvent, IDisposable
{
	private readonly IProfilerConsumer _consumer; //Field offset: 0x10
	private readonly Stopwatch _stopwatch; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Label>k__BackingField; //Field offset: 0x28

	public override double ElapsedMilliseconds
	{
		 get { } //Length: 111
	}

	public override string Label
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override string Source
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ProfilerEvent(IProfilerConsumer consumer, string source, string label) { }

	public override void Dispose() { }

	public override double get_ElapsedMilliseconds() { }

	[CompilerGenerated]
	public override string get_Label() { }

	[CompilerGenerated]
	public override string get_Source() { }

}

