namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(2)]
internal struct CustomAttributeNamedArgument
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CustomAttributeNamedArgumentKind <Kind>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly TType <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly object <Value>k__BackingField; //Field offset: 0x0

	public CustomAttributeNamedArgumentKind Kind
	{
		[CompilerGenerated]
		 get { } //Length: 68
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 64
	}

	[Nullable(1)]
	public TType Type
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 209
	}

	public object Value
	{
		[CompilerGenerated]
		 get { } //Length: 68
	}

	public CustomAttributeNamedArgument`1(string name, CustomAttributeNamedArgumentKind kind, TType type, object value) { }

	[CompilerGenerated]
	public CustomAttributeNamedArgumentKind get_Kind() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public TType get_Type() { }

	[CompilerGenerated]
	public object get_Value() { }

}

