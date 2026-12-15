namespace System.Text.Json.Serialization.Metadata;

public sealed class JsonTypeInfo : JsonTypeInfo
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		public Func<Object> untypedCreateObject; //Field offset: 0x0

		public <>c__DisplayClass37_0() { }

		internal T <SetCreateObject>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_1
	{
		public Func<T> typedDelegate; //Field offset: 0x0

		public <>c__DisplayClass37_1() { }

		internal object <SetCreateObject>b__1() { }

	}

	private Action<Utf8JsonWriter, T> _serialize; //Field offset: 0x0
	private Func<T> _typedCreateObject; //Field offset: 0x0
	[CompilerGenerated]
	private readonly JsonConverter<T> <EffectiveConverter>k__BackingField; //Field offset: 0x0

	[Nullable(1)]
	internal JsonConverter<T> EffectiveConverter
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public internal Action<Utf8JsonWriter, T> SerializeHandler
	{
		 get { } //Length: 8
		internal set { } //Length: 58
	}

	internal JsonTypeInfo`1(JsonConverter converter, JsonSerializerOptions options) { }

	virtual JsonPropertyInfo CreateJsonPropertyInfo(JsonTypeInfo declaringTypeInfo, Type declaringType, JsonSerializerOptions options) { }

	virtual JsonPropertyInfo CreatePropertyInfoForTypeInfo() { }

	internal T Deserialize(ref Utf8JsonReader reader, ref ReadStack state) { }

	[CompilerGenerated]
	internal JsonConverter<T> get_EffectiveConverter() { }

	public Action<Utf8JsonWriter, T> get_SerializeHandler() { }

	internal void Serialize(Utf8JsonWriter writer, in T rootValue, object rootValueBoxed = null) { }

	internal virtual void SerializeAsObject(Utf8JsonWriter writer, object rootValue) { }

	internal void set_SerializeHandler(Action<Utf8JsonWriter, T> value) { }

	virtual void SetCreateObject(Delegate createObject) { }

}

