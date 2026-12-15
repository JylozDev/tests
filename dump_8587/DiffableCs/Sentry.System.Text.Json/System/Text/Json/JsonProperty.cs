namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct JsonProperty
{
	[CompilerGenerated]
	private readonly JsonElement <Value>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <_name>k__BackingField; //Field offset: 0x10

	[Nullable(2)]
	private string _name
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string DebuggerDisplay
	{
		private get { } //Length: 133
	}

	public string Name
	{
		 get { } //Length: 38
	}

	public JsonElement Value
	{
		[CompilerGenerated]
		 get { } //Length: 10
	}

	internal JsonProperty(JsonElement value, string name = null) { }

	internal bool EscapedNameEquals(ReadOnlySpan<Byte> utf8Text) { }

	[CompilerGenerated]
	private string get__name() { }

	private string get_DebuggerDisplay() { }

	public string get_Name() { }

	[CompilerGenerated]
	public JsonElement get_Value() { }

	[NullableContext(2)]
	public bool NameEquals(string text) { }

	[NullableContext(0)]
	public bool NameEquals(ReadOnlySpan<Byte> utf8Text) { }

	[NullableContext(0)]
	public bool NameEquals(ReadOnlySpan<Char> text) { }

	public virtual string ToString() { }

	public void WriteTo(Utf8JsonWriter writer) { }

}

