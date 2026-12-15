namespace Sentry.Protocol;

[DebuggerDisplay("\\{ Value = {Value}, Type = {Type} \\}")]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct SentryAttribute
{
	[CompilerGenerated]
	[Nullable(2)]
	private readonly object <Value>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Type>k__BackingField; //Field offset: 0x8

	[Nullable(2)]
	public string Type
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public object Value
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 4
	}

	public SentryAttribute(object value) { }

	public SentryAttribute(object value, string type) { }

	internal static SentryAttribute CreateBoolean(object value) { }

	internal static SentryAttribute CreateDouble(object value) { }

	internal static SentryAttribute CreateInteger(object value) { }

	internal static SentryAttribute CreateString(object value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Type() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public object get_Value() { }

}

