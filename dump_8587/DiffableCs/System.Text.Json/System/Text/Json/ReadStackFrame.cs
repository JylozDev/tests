namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal struct ReadStackFrame
{
	public JsonPropertyInfo JsonPropertyInfo; //Field offset: 0x0
	public StackFramePropertyState PropertyState; //Field offset: 0x8
	public bool UseExtensionProperty; //Field offset: 0x9
	public Byte[] JsonPropertyName; //Field offset: 0x10
	public string JsonPropertyNameAsString; //Field offset: 0x18
	public object DictionaryKey; //Field offset: 0x20
	public int OriginalDepth; //Field offset: 0x28
	public object ReturnValue; //Field offset: 0x30
	public JsonTypeInfo JsonTypeInfo; //Field offset: 0x38
	public StackFrameObjectState ObjectState; //Field offset: 0x40
	public bool CanContainMetadata; //Field offset: 0x41
	public MetadataPropertyName LatestMetadataPropertyName; //Field offset: 0x42
	public MetadataPropertyName MetadataPropertyNames; //Field offset: 0x43
	public PolymorphicSerializationState PolymorphicSerializationState; //Field offset: 0x44
	public JsonTypeInfo PolymorphicJsonTypeInfo; //Field offset: 0x48
	public int PropertyIndex; //Field offset: 0x50
	public PropertyRefCacheBuilder PropertyRefCacheBuilder; //Field offset: 0x58
	public ArgumentState CtorArgumentState; //Field offset: 0x60
	public Nullable<JsonNumberHandling> NumberHandling; //Field offset: 0x68
	public BitArray AssignedProperties; //Field offset: 0x70
	public bool HasParentObject; //Field offset: 0x78
	public bool IsPopulating; //Field offset: 0x79

	public JsonTypeInfo BaseJsonTypeInfo
	{
		 get { } //Length: 16
	}

	public void EndConstructorParameter() { }

	public void EndElement() { }

	public void EndProperty() { }

	public JsonTypeInfo get_BaseJsonTypeInfo() { }

	internal void InitializePropertiesValidationState(JsonTypeInfo typeInfo) { }

	public bool IsProcessingDictionary() { }

	public bool IsProcessingEnumerable() { }

	public void MarkPropertyAsRead(JsonPropertyInfo propertyInfo) { }

	internal void ValidateAllRequiredPropertiesAreRead(JsonTypeInfo typeInfo) { }

}

