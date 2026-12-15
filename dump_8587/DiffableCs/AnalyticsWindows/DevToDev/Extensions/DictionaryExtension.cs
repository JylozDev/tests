namespace DevToDev.Extensions;

[Extension]
internal static class DictionaryExtension
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, String>, String> <>9__1_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, String>, String> <>9__1_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <Copy>b__1_0(KeyValuePair<String, String> item) { }

		internal string <Copy>b__1_1(KeyValuePair<String, String> item) { }

	}


	[Extension]
	public static Dictionary<String, String> Copy(IDictionary<String, String> source) { }

	[Extension]
	public static Dictionary<String, String> Copy(IReadOnlyDictionary<String, String> source) { }

}

