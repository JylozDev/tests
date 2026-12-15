namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class NoOpTransaction : NoOpSpan, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
{
	[CompilerGenerated]
	private static readonly ITransactionTracer <Instance>k__BackingField; //Field offset: 0x0

	public override IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 78
	}

	public override SentryContexts Contexts
	{
		 get { } //Length: 68
		 set { } //Length: 3
	}

	[Nullable(2)]
	public override string Distribution
	{
		[NullableContext(2)]
		 get { } //Length: 18
		[NullableContext(2)]
		 set { } //Length: 3
	}

	[Nullable(2)]
	public override string Environment
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	public override IReadOnlyList<String> Fingerprint
	{
		 get { } //Length: 78
		 set { } //Length: 3
	}

	public static ITransactionTracer Instance
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public override Nullable<Boolean> IsParentSampled
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public override Nullable<SentryLevel> Level
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public override string Name
	{
		 get { } //Length: 18
		 set { } //Length: 3
	}

	public override TransactionNameSource NameSource
	{
		 get { } //Length: 3
	}

	[Nullable(2)]
	public override string Platform
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	[Nullable(2)]
	public override string Release
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	public override SentryRequest Request
	{
		 get { } //Length: 68
		 set { } //Length: 3
	}

	public override SdkVersion Sdk
	{
		 get { } //Length: 64
	}

	public override IReadOnlyCollection<ISpan> Spans
	{
		 get { } //Length: 78
	}

	[Nullable(2)]
	public override string TransactionName
	{
		[NullableContext(2)]
		 get { } //Length: 3
		[NullableContext(2)]
		 set { } //Length: 3
	}

	public override SentryUser User
	{
		 get { } //Length: 68
		 set { } //Length: 3
	}

	private static NoOpTransaction() { }

	protected NoOpTransaction() { }

	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public override IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public override SentryContexts get_Contexts() { }

	[NullableContext(2)]
	public override string get_Distribution() { }

	[NullableContext(2)]
	public override string get_Environment() { }

	public override IReadOnlyList<String> get_Fingerprint() { }

	[CompilerGenerated]
	public static ITransactionTracer get_Instance() { }

	public override Nullable<Boolean> get_IsParentSampled() { }

	public override Nullable<SentryLevel> get_Level() { }

	public override string get_Name() { }

	public override TransactionNameSource get_NameSource() { }

	[NullableContext(2)]
	public override string get_Platform() { }

	[NullableContext(2)]
	public override string get_Release() { }

	public override SentryRequest get_Request() { }

	public override SdkVersion get_Sdk() { }

	public override IReadOnlyCollection<ISpan> get_Spans() { }

	[NullableContext(2)]
	public override string get_TransactionName() { }

	public override SentryUser get_User() { }

	[NullableContext(2)]
	public override ISpan GetLastActiveSpan() { }

	public override void set_Contexts(SentryContexts value) { }

	[NullableContext(2)]
	public override void set_Distribution(string value) { }

	[NullableContext(2)]
	public override void set_Environment(string value) { }

	public override void set_Fingerprint(IReadOnlyList<String> value) { }

	public override void set_IsParentSampled(Nullable<Boolean> value) { }

	public override void set_Level(Nullable<SentryLevel> value) { }

	public override void set_Name(string value) { }

	[NullableContext(2)]
	public override void set_Platform(string value) { }

	[NullableContext(2)]
	public override void set_Release(string value) { }

	public override void set_Request(SentryRequest value) { }

	[NullableContext(2)]
	public override void set_TransactionName(string value) { }

	public override void set_User(SentryUser value) { }

}

