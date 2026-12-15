namespace System.Text.Json.Serialization.Metadata;

[IsReadOnly]
internal struct ParameterRef
{
	public readonly ulong Key; //Field offset: 0x0
	public readonly JsonParameterInfo Info; //Field offset: 0x8
	public readonly Byte[] NameFromJson; //Field offset: 0x10

	public ParameterRef(ulong key, JsonParameterInfo info, Byte[] nameFromJson) { }

}

