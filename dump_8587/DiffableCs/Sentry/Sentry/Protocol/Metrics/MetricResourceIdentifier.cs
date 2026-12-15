namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal struct MetricResourceIdentifier : IEquatable<MetricResourceIdentifier>
{
	[CompilerGenerated]
	private MetricType <MetricType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <Key>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private MeasurementUnit <Unit>k__BackingField; //Field offset: 0x10

	public string Key
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MetricType MetricType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public MeasurementUnit Unit
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public MetricResourceIdentifier(MetricType MetricType, string Key, MeasurementUnit Unit) { }

	[CompilerGenerated]
	[IsReadOnly]
	public void Deconstruct(out MetricType MetricType, out string Key, out MeasurementUnit Unit) { }

	[CompilerGenerated]
	[IsReadOnly]
	[NullableContext(0)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override bool Equals(MetricResourceIdentifier other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Key() { }

	[CompilerGenerated]
	[IsReadOnly]
	public MetricType get_MetricType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public MeasurementUnit get_Unit() { }

	[CompilerGenerated]
	[IsReadOnly]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(MetricResourceIdentifier left, MetricResourceIdentifier right) { }

	[CompilerGenerated]
	public static bool op_Inequality(MetricResourceIdentifier left, MetricResourceIdentifier right) { }

	[CompilerGenerated]
	[IsReadOnly]
	[NullableContext(0)]
	private bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Key(string value) { }

	[CompilerGenerated]
	public void set_MetricType(MetricType value) { }

	[CompilerGenerated]
	public void set_Unit(MeasurementUnit value) { }

	public virtual string ToString() { }

}

