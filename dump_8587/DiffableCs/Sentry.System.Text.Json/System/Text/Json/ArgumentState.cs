namespace System.Text.Json;

internal sealed class ArgumentState
{
	public object Arguments; //Field offset: 0x10
	public ValueTuple<JsonPropertyInfo, JsonReaderState, Int64, Byte[], String>[] FoundProperties; //Field offset: 0x18
	public ValueTuple<JsonPropertyInfo, Object, String>[] FoundPropertiesAsync; //Field offset: 0x20
	public int FoundPropertyCount; //Field offset: 0x28
	public JsonParameterInfo JsonParameterInfo; //Field offset: 0x30
	public int ParameterIndex; //Field offset: 0x38
	public List<ParameterRef> ParameterRefCache; //Field offset: 0x40

	public ArgumentState() { }

}

