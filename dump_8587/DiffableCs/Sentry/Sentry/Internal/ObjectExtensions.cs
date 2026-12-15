namespace Sentry.Internal;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ObjectExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 2})]
		public static CreateValueCallback<Object, Dictionary<String, Object>> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Dictionary<String, Object> <AssociatedProperties>b__3_0(object _) { }

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 1, 2})]
	private static readonly ConditionalWeakTable<Object, Dictionary`2<String, Object>> <Map>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 1, 2})]
	private static ConditionalWeakTable<Object, Dictionary`2<String, Object>> Map
	{
		[CompilerGenerated]
		private get { } //Length: 78
	}

	private static ObjectExtensions() { }

	[Extension]
	private static Dictionary<String, Object> AssociatedProperties(object source) { }

	[CompilerGenerated]
	private static ConditionalWeakTable<Object, Dictionary`2<String, Object>> get_Map() { }

	[Extension]
	[NullableContext(2)]
	public static T GetFused(object source, string propertyName = null) { }

	[Extension]
	public static void SetFused(object source, string propertyName, object value) { }

	[Extension]
	public static void SetFused(object source, T value) { }

}

