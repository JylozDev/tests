namespace System.Text.Json.Serialization.Converters;

internal sealed class ICollectionOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TCollection, TElement> <>9; //Field offset: 0x0
		public static Func<Object> <>9__4_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal object <ConfigureJsonTypeInfo>b__4_0() { }

	}


	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public ICollectionOfTConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	internal virtual void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_CanPopulate() { }

}

