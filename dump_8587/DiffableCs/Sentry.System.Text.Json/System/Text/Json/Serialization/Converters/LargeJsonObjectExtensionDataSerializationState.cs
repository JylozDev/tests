namespace System.Text.Json.Serialization.Converters;

internal sealed class LargeJsonObjectExtensionDataSerializationState
{
	public const int LargeObjectThreshold = 25; //Field offset: 0x0
	private readonly Dictionary<String, JsonNode> _tempDictionary; //Field offset: 0x10
	[CompilerGenerated]
	private readonly JsonObject <Destination>k__BackingField; //Field offset: 0x18

	public JsonObject Destination
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LargeJsonObjectExtensionDataSerializationState(JsonObject destination) { }

	public void AddProperty(string key, JsonNode value) { }

	public void Complete() { }

	[CompilerGenerated]
	public JsonObject get_Destination() { }

}

