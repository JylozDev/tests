namespace Sentry;

public interface ITransactionTracer : ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
{

	public Nullable<Boolean> IsParentSampled
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[Nullable(1)]
	public string Name
	{
		[NullableContext(1)]
		 get { } //Length: 0
		[NullableContext(1)]
		 set { } //Length: 0
	}

	[Nullable(1)]
	public IReadOnlyCollection<ISpan> Spans
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public Nullable<Boolean> get_IsParentSampled() { }

	[NullableContext(1)]
	public string get_Name() { }

	[NullableContext(1)]
	public IReadOnlyCollection<ISpan> get_Spans() { }

	[NullableContext(2)]
	public ISpan GetLastActiveSpan() { }

	public void set_IsParentSampled(Nullable<Boolean> value) { }

	[NullableContext(1)]
	public void set_Name(string value) { }

}

