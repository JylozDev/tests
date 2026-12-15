namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal class CounterMetric : Metric
{
	[CompilerGenerated]
	private sealed class <SerializedStatsdValues>d__8 : IEnumerable<IConvertible>, IEnumerable, IEnumerator<IConvertible>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConvertible <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public CounterMetric <>4__this; //Field offset: 0x28

		private override IConvertible System.Collections.Generic.IEnumerator<System.IConvertible>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <SerializedStatsdValues>d__8(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IConvertible> System.Collections.Generic.IEnumerable<System.IConvertible>.GetEnumerator() { }

		[DebuggerHidden]
		private override IConvertible System.Collections.Generic.IEnumerator<System.IConvertible>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private double <Value>k__BackingField; //Field offset: 0x58

	public private double Value
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CounterMetric() { }

	public CounterMetric(string key, double value, Nullable<MeasurementUnit> unit = null, IDictionary<String, String> tags = null, Nullable<DateTimeOffset> timestamp = null) { }

	public virtual void Add(double value) { }

	[CompilerGenerated]
	public double get_Value() { }

	[IteratorStateMachine(typeof(<SerializedStatsdValues>d__8))]
	protected virtual IEnumerable<IConvertible> SerializedStatsdValues() { }

	[CompilerGenerated]
	private void set_Value(double value) { }

	protected virtual void WriteValues(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

