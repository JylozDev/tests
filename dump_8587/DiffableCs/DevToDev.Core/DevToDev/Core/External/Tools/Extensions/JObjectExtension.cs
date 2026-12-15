namespace DevToDev.Core.External.Tools.Extensions;

[Extension]
internal static class JObjectExtension
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JProperty, String> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetKeys>b__0_0(JProperty x) { }

	}


	[Extension]
	public static void AddAsElementOfArrayIfNotNullOrEmpty(JObject json, string key, string value) { }

	[Extension]
	public static void AddBoxedPrimitive(JObject json, string key, object value) { }

	[Extension]
	public static void AddIfValueNotDefault(JObject json, string key, double value) { }

	[Extension]
	public static void AddIfValueNotDefault(JObject json, string key, long value) { }

	[Extension]
	public static void AddIfValueNotDefault(JObject json, string key, Nullable<Int64> value) { }

	[Extension]
	public static void AddIfValueNotNull(JObject json, string key, JObject value) { }

	[Extension]
	public static void AddIfValueNotNull(JObject json, string key, Nullable<Boolean> value) { }

	[Extension]
	public static void AddIfValueNotNull(JObject json, string key, Nullable<Int64> value) { }

	[Extension]
	public static void AddIfValueNotNull(JObject json, string key, Nullable<Double> value) { }

	[Extension]
	public static void AddIfValueNotNullOrEmpty(JObject json, string key, string value) { }

	[Extension]
	public static List<String> GetKeys(JObject json) { }

	[Extension]
	public static T GetValue(JObject json, string key) { }

	[Extension]
	public static void SafeValueGetter(JObject jsonObject, string json, string key, Action<T> onResult) { }

	[Extension]
	public static bool TryGetBoxedPrimitiveValue(JObject json, string key, out object result) { }

	[Extension]
	public static bool TryGetBoxedPrimitiveValue(JToken token, out object result) { }

	[Extension]
	public static T TryGetValue(JObject json, string key, T defaultValue) { }

	[Extension]
	public static bool TryGetValue(JObject json, string key, out T value) { }

	[Extension]
	public static T UnsafeGetValue(JObject json, string key) { }

}

