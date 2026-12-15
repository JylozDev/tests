namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct JsonProperty
{
	[CompilerGenerated]
	private readonly JsonElement <Value>k__BackingField; //Field offset: 0x0

	public string Name
	{
		 get { } //Length: 104
	}

	public JsonElement Value
	{
		[CompilerGenerated]
		 get { } //Length: 10
	}

	internal JsonProperty(JsonElement value) { }

	internal bool EscapedNameEquals(ReadOnlySpan<Byte> utf8Text) { }

	public string get_Name() { }

	[CompilerGenerated]
	public JsonElement get_Value() { }

	public virtual string ToString() { }

}

