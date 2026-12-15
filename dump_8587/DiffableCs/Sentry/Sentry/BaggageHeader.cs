namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class BaggageHeader
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, Boolean> <>9__10_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__10_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__10_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IGrouping`2<String, String>, String> <>9__10_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IGrouping`2<String, String>, String> <>9__10_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__11_0; //Field offset: 0x30
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, Boolean> <>9__13_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, KeyValuePair`2<String, String>> <>9__13_1; //Field offset: 0x40
		[Nullable(0)]
		public static Func<BaggageHeader, IEnumerable`1<KeyValuePair`2<String, String>>> <>9__14_0; //Field offset: 0x48
		[Nullable(0)]
		public static Func<Char, Boolean> <>9__15_0; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Create>b__13_0(KeyValuePair<String, String> member) { }

		[NullableContext(0)]
		internal KeyValuePair<String, String> <Create>b__13_1(KeyValuePair<String, String> kvp) { }

		[NullableContext(0)]
		internal bool <GetSentryMembers>b__10_0(KeyValuePair<String, String> kvp) { }

		[NullableContext(0)]
		internal string <GetSentryMembers>b__10_1(KeyValuePair<String, String> kvp) { }

		[NullableContext(0)]
		internal string <GetSentryMembers>b__10_2(KeyValuePair<String, String> kvp) { }

		[NullableContext(0)]
		internal string <GetSentryMembers>b__10_3(IGrouping<String, String> g) { }

		[NullableContext(0)]
		internal string <GetSentryMembers>b__10_4(IGrouping<String, String> g) { }

		internal bool <IsValidKey>b__15_0(char c) { }

		[NullableContext(0)]
		internal IEnumerable<KeyValuePair`2<String, String>> <Merge>b__14_0(BaggageHeader x) { }

		[NullableContext(0)]
		internal string <ToString>b__11_0(KeyValuePair<String, String> x) { }

	}

	internal const string HttpHeaderName = "baggage"; //Field offset: 0x0
	internal const string SentryKeyPrefix = "sentry-"; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private static IDiagnosticLogger <Logger>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	private readonly IReadOnlyList<KeyValuePair`2<String, String>> <Members>k__BackingField; //Field offset: 0x10

	[Nullable(2)]
	internal static IDiagnosticLogger Logger
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 78
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 105
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	internal IReadOnlyList<KeyValuePair`2<String, String>> Members
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	private static BaggageHeader() { }

	private BaggageHeader(IEnumerable<KeyValuePair`2<String, String>> members) { }

	internal static BaggageHeader Create(IEnumerable<KeyValuePair`2<String, String>> items, bool useSentryPrefix = false) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static IDiagnosticLogger get_Logger() { }

	[CompilerGenerated]
	internal IReadOnlyList<KeyValuePair`2<String, String>> get_Members() { }

	internal Dictionary<String, String> GetSentryMembers() { }

	[NullableContext(2)]
	private static bool IsValidKey(string key) { }

	internal static BaggageHeader Merge(IEnumerable<BaggageHeader> baggageHeaders) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static void set_Logger(IDiagnosticLogger value) { }

	public virtual string ToString() { }

	internal static BaggageHeader TryParse(string baggage, bool onlySentry = false) { }

}

