namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal abstract class Metric : ISentryJsonSerializable, ISerializable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		private struct <<SerializeAsync>g__Write|0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public <>c__DisplayClass21_0 <>4__this; //Field offset: 0x20
			[Nullable(0)]
			public string content; //Field offset: 0x28
			private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(0)]
		public Stream stream; //Field offset: 0x10
		public CancellationToken cancellationToken; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		[AsyncStateMachine(typeof(<<SerializeAsync>g__Write|0>d))]
		internal Task <SerializeAsync>g__Write|0(string content) { }

	}

	[CompilerGenerated]
	private struct <SerializeAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		public Metric <>4__this; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass21_0 <>8__1; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private IDictionary<String, String> <tags>5__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		private TaskAwaiter <>u__2; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<IConvertible> <>7__wrap2; //Field offset: 0x60
		private bool <first>5__4; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		private IEnumerator<KeyValuePair`2<String, String>> <>7__wrap4; //Field offset: 0x70
		[Nullable(0)]
		private string <key>5__6; //Field offset: 0x78
		[Nullable(0)]
		private string <value>5__7; //Field offset: 0x80

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly SentryId <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Nullable<MeasurementUnit> <Unit>k__BackingField; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private IDictionary<String, String> _tags; //Field offset: 0x50

	public SentryId EventId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private string StatsdType
	{
		private get { } //Length: 467
	}

	public IDictionary<String, String> Tags
	{
		 get { } //Length: 122
	}

	public DateTimeOffset Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Nullable<MeasurementUnit> Unit
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	protected Metric() { }

	protected Metric(string key, Nullable<MeasurementUnit> unit = null, IDictionary<String, String> tags = null, Nullable<DateTimeOffset> timestamp = null) { }

	public abstract void Add(double value) { }

	[CompilerGenerated]
	public SentryId get_EventId() { }

	[CompilerGenerated]
	public string get_Key() { }

	private string get_StatsdType() { }

	public IDictionary<String, String> get_Tags() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	[CompilerGenerated]
	public Nullable<MeasurementUnit> get_Unit() { }

	public override void Serialize(Stream stream, IDiagnosticLogger logger) { }

	[AsyncStateMachine(typeof(<SerializeAsync>d__21))]
	public override Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

	protected abstract IEnumerable<IConvertible> SerializedStatsdValues() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

	protected abstract void WriteValues(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

