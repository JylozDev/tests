namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal class GaugeMetric : Metric
{
	[CompilerGenerated]
	private sealed class <SerializedStatsdValues>d__27 : IEnumerable<IConvertible>, IEnumerable, IEnumerator<IConvertible>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IConvertible <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public GaugeMetric <>4__this; //Field offset: 0x28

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
		public <SerializedStatsdValues>d__27(int <>1__state) { }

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
	[CompilerGenerated]
	private readonly double <First>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private double <Min>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private double <Max>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private double <Sum>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private double <Count>k__BackingField; //Field offset: 0x80

	public private double Count
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public double First
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public private double Max
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private double Min
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private double Sum
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private double Value
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public GaugeMetric() { }

	public GaugeMetric(string key, double value, Nullable<MeasurementUnit> unit = null, IDictionary<String, String> tags = null, Nullable<DateTimeOffset> timestamp = null) { }

	public virtual void Add(double value) { }

	[CompilerGenerated]
	public double get_Count() { }

	[CompilerGenerated]
	public double get_First() { }

	[CompilerGenerated]
	public double get_Max() { }

	[CompilerGenerated]
	public double get_Min() { }

	[CompilerGenerated]
	public double get_Sum() { }

	[CompilerGenerated]
	public double get_Value() { }

	[IteratorStateMachine(typeof(<SerializedStatsdValues>d__27))]
	protected virtual IEnumerable<IConvertible> SerializedStatsdValues() { }

	[CompilerGenerated]
	private void set_Count(double value) { }

	[CompilerGenerated]
	private void set_Max(double value) { }

	[CompilerGenerated]
	private void set_Min(double value) { }

	[CompilerGenerated]
	private void set_Sum(double value) { }

	[CompilerGenerated]
	private void set_Value(double value) { }

	protected virtual void WriteValues(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

