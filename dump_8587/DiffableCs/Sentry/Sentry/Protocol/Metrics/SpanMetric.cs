namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal class SpanMetric : IEquatable<SpanMetric>
{
	[CompilerGenerated]
	private readonly MetricType <MetricType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly MeasurementUnit <Unit>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private readonly IDictionary<String, String> <Tags>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private double <Min>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private double <Max>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private double <Sum>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private double <Count>k__BackingField; //Field offset: 0x50

	public private double Count
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public string ExportKey
	{
		 get { } //Length: 148
	}

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private double Max
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public MetricType MetricType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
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

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public IDictionary<String, String> Tags
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MeasurementUnit Unit
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	[CompilerGenerated]
	protected SpanMetric(SpanMetric original) { }

	public SpanMetric(MetricType MetricType, string key, double value, MeasurementUnit unit, IDictionary<String, String> tags = null) { }

	[CompilerGenerated]
	public override SpanMetric <Clone>$() { }

	public void Add(double value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SpanMetric other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public double get_Count() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	public string get_ExportKey() { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public double get_Max() { }

	[CompilerGenerated]
	public MetricType get_MetricType() { }

	[CompilerGenerated]
	public double get_Min() { }

	[CompilerGenerated]
	public double get_Sum() { }

	[CompilerGenerated]
	public IDictionary<String, String> get_Tags() { }

	[CompilerGenerated]
	public MeasurementUnit get_Unit() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SpanMetric left, SpanMetric right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SpanMetric left, SpanMetric right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	private void set_Count(double value) { }

	[CompilerGenerated]
	public void set_Key(string value) { }

	[CompilerGenerated]
	private void set_Max(double value) { }

	[CompilerGenerated]
	public void set_MetricType(MetricType value) { }

	[CompilerGenerated]
	private void set_Min(double value) { }

	[CompilerGenerated]
	private void set_Sum(double value) { }

	[CompilerGenerated]
	public void set_Tags(IDictionary<String, String> value) { }

	[CompilerGenerated]
	public void set_Unit(MeasurementUnit value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

