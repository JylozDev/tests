namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct CustomAttributeTypedArgument
{
	[CompilerGenerated]
	private readonly TType <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly object <Value>k__BackingField; //Field offset: 0x0

	public TType Type
	{
		[CompilerGenerated]
		 get { } //Length: 205
	}

	[Nullable(2)]
	public object Value
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 68
	}

	public CustomAttributeTypedArgument`1(TType type, object value) { }

	[CompilerGenerated]
	public TType get_Type() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public object get_Value() { }

}

