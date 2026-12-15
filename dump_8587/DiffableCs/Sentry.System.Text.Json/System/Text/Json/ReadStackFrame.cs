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
	public object ReturnValue; //Field offset: 0x28
	public JsonTypeInfo JsonTypeInfo; //Field offset: 0x30
	public StackFrameObjectState ObjectState; //Field offset: 0x38
	public LargeJsonObjectExtensionDataSerializationState LargeJsonObjectExtensionDataSerializationState; //Field offset: 0x40
	public bool CanContainMetadata; //Field offset: 0x48
	public MetadataPropertyName LatestMetadataPropertyName; //Field offset: 0x49
	public MetadataPropertyName MetadataPropertyNames; //Field offset: 0x4A
	public PolymorphicSerializationState PolymorphicSerializationState; //Field offset: 0x4B
	public JsonTypeInfo PolymorphicJsonTypeInfo; //Field offset: 0x50
	public int PropertyIndex; //Field offset: 0x58
	public List<PropertyRef> PropertyRefCache; //Field offset: 0x60
	public ArgumentState CtorArgumentState; //Field offset: 0x68
	public Nullable<JsonNumberHandling> NumberHandling; //Field offset: 0x70
	public BitArray RequiredPropertiesSet; //Field offset: 0x78
	public bool HasParentObject; //Field offset: 0x80
	public bool IsPopulating; //Field offset: 0x81

	public JsonTypeInfo BaseJsonTypeInfo
	{
		 get { } //Length: 16
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string DebuggerDisplay
	{
		private get { } //Length: 265
	}

	public void EndConstructorParameter() { }

	public void EndElement() { }

	public void EndProperty() { }

	public JsonTypeInfo get_BaseJsonTypeInfo() { }

	private string get_DebuggerDisplay() { }

	internal void InitializeRequiredPropertiesValidationState(JsonTypeInfo typeInfo) { }

	public bool IsProcessingDictionary() { }

	public bool IsProcessingEnumerable() { }

	public void MarkRequiredPropertyAsRead(JsonPropertyInfo propertyInfo) { }

	internal void ValidateAllRequiredPropertiesAreRead(JsonTypeInfo typeInfo) { }

}

