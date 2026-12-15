namespace System.Text.Json.Serialization.Converters;

internal sealed class IListConverter : JsonCollectionConverter<TCollection, Object>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TCollection> <>9; //Field offset: 0x0
		public static Func<Object> <>9__5_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal object <ConfigureJsonTypeInfo>b__5_0() { }

	}


	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public IListConverter`1() { }

	protected virtual void Add(in object value, ref ReadStack state) { }

	internal virtual void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_CanPopulate() { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state) { }

}

