namespace Sentry;

public interface ISpan : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
{

	[Nullable(2)]
	public string Description
	{
		[NullableContext(2)]
		 get { } //Length: 0
		[NullableContext(2)]
		 set { } //Length: 0
	}

	[Nullable(1)]
	public string Operation
	{
		[NullableContext(1)]
		 get { } //Length: 0
		[NullableContext(1)]
		 set { } //Length: 0
	}

	public Nullable<SpanStatus> Status
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void Finish() { }

	public void Finish(SpanStatus status) { }

	[NullableContext(1)]
	public void Finish(Exception exception, SpanStatus status) { }

	[NullableContext(1)]
	public void Finish(Exception exception) { }

	[NullableContext(2)]
	public string get_Description() { }

	[NullableContext(1)]
	public string get_Operation() { }

	public Nullable<SpanStatus> get_Status() { }

	[NullableContext(2)]
	public void set_Description(string value) { }

	[NullableContext(1)]
	public void set_Operation(string value) { }

	public void set_Status(Nullable<SpanStatus> value) { }

	[NullableContext(1)]
	public ISpan StartChild(string operation) { }

}

