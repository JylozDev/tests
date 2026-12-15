namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
public sealed class Measurement : ISentryJsonSerializable
{
	[CompilerGenerated]
	private readonly object <Value>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MeasurementUnit <Unit>k__BackingField; //Field offset: 0x18

	public MeasurementUnit Unit
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public object Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private Measurement(object value, MeasurementUnit unit) { }

	internal Measurement(int value, MeasurementUnit unit = null) { }

	internal Measurement(long value, MeasurementUnit unit = null) { }

	internal Measurement(ulong value, MeasurementUnit unit = null) { }

	internal Measurement(double value, MeasurementUnit unit = null) { }

	public static Measurement FromJson(JsonElement json) { }

	[CompilerGenerated]
	public MeasurementUnit get_Unit() { }

	[CompilerGenerated]
	public object get_Value() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

