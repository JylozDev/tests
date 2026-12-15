namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState::Never (1))]
public sealed class JsonObjectInfoValues
{
	[CompilerGenerated]
	private readonly Func<T> <ObjectCreator>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Func<Object[], T> <ObjectWithParameterizedConstructorCreator>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Func<JsonSerializerContext, JsonPropertyInfo[]> <PropertyMetadataInitializer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Func<JsonParameterInfoValues[]> <ConstructorParameterMetadataInitializer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Func<ICustomAttributeProvider> <ConstructorAttributeProviderFactory>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly JsonNumberHandling <NumberHandling>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Action<Utf8JsonWriter, T> <SerializeHandler>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<ICustomAttributeProvider> ConstructorAttributeProviderFactory
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Func<JsonParameterInfoValues[]> ConstructorParameterMetadataInitializer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public JsonNumberHandling NumberHandling
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<T> ObjectCreator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 1})]
	public Func<Object[], T> ObjectWithParameterizedConstructorCreator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 1})]
	public Func<JsonSerializerContext, JsonPropertyInfo[]> PropertyMetadataInitializer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Action<Utf8JsonWriter, T> SerializeHandler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public JsonObjectInfoValues`1() { }

	[CompilerGenerated]
	public Func<ICustomAttributeProvider> get_ConstructorAttributeProviderFactory() { }

	[CompilerGenerated]
	public Func<JsonParameterInfoValues[]> get_ConstructorParameterMetadataInitializer() { }

	[CompilerGenerated]
	public JsonNumberHandling get_NumberHandling() { }

	[CompilerGenerated]
	public Func<T> get_ObjectCreator() { }

	[CompilerGenerated]
	public Func<Object[], T> get_ObjectWithParameterizedConstructorCreator() { }

	[CompilerGenerated]
	public Func<JsonSerializerContext, JsonPropertyInfo[]> get_PropertyMetadataInitializer() { }

	[CompilerGenerated]
	public Action<Utf8JsonWriter, T> get_SerializeHandler() { }

	[CompilerGenerated]
	public void set_ConstructorAttributeProviderFactory(Func<ICustomAttributeProvider> value) { }

	[CompilerGenerated]
	public void set_ConstructorParameterMetadataInitializer(Func<JsonParameterInfoValues[]> value) { }

	[CompilerGenerated]
	public void set_ObjectCreator(Func<T> value) { }

	[CompilerGenerated]
	public void set_ObjectWithParameterizedConstructorCreator(Func<Object[], T> value) { }

	[CompilerGenerated]
	public void set_PropertyMetadataInitializer(Func<JsonSerializerContext, JsonPropertyInfo[]> value) { }

	[CompilerGenerated]
	public void set_SerializeHandler(Action<Utf8JsonWriter, T> value) { }

}

