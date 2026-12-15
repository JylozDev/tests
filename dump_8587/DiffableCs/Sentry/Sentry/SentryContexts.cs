namespace Sentry;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class SentryContexts : IDictionary<String, Object>, ICollection<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Object>, String> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <WriteTo>b__23_0(KeyValuePair<String, Object> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public KeyValuePair<String, Object> kv; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal object <CopyTo>b__0(string _) { }

		internal object <CopyTo>b__1(string _, object existing) { }

	}

	private readonly ConcurrentDictionary<String, Object> _innerDictionary; //Field offset: 0x10

	public App App
	{
		 get { } //Length: 77
	}

	public Browser Browser
	{
		 get { } //Length: 77
	}

	public override int Count
	{
		 get { } //Length: 68
	}

	public Device Device
	{
		 get { } //Length: 77
	}

	[Nullable(2)]
	public SentryFeedback Feedback
	{
		[NullableContext(2)]
		 get { } //Length: 77
		[NullableContext(2)]
		 set { } //Length: 157
	}

	public Gpu Gpu
	{
		 get { } //Length: 77
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public override object Item
	{
		 get { } //Length: 83
		 set { } //Length: 99
	}

	public override ICollection<String> Keys
	{
		 get { } //Length: 68
	}

	public OperatingSystem OperatingSystem
	{
		 get { } //Length: 77
	}

	public Response Response
	{
		 get { } //Length: 77
	}

	public Runtime Runtime
	{
		 get { } //Length: 77
	}

	public Trace Trace
	{
		 get { } //Length: 77
	}

	public override ICollection<Object> Values
	{
		 get { } //Length: 68
	}

	public SentryContexts() { }

	public override void Add(KeyValuePair<String, Object> item) { }

	public override void Add(string key, object value) { }

	public override void Clear() { }

	internal SentryContexts Clone() { }

	public override bool Contains(KeyValuePair<String, Object> item) { }

	public override bool ContainsKey(string key) { }

	internal void CopyTo(SentryContexts to) { }

	public override void CopyTo(KeyValuePair<String, Object>[] array, int arrayIndex) { }

	public static SentryContexts FromJson(JsonElement json) { }

	public App get_App() { }

	public Browser get_Browser() { }

	public override int get_Count() { }

	public Device get_Device() { }

	[NullableContext(2)]
	public SentryFeedback get_Feedback() { }

	public Gpu get_Gpu() { }

	public override bool get_IsReadOnly() { }

	public override object get_Item(string key) { }

	public override ICollection<String> get_Keys() { }

	public OperatingSystem get_OperatingSystem() { }

	public Response get_Response() { }

	public Runtime get_Runtime() { }

	public Trace get_Trace() { }

	public override ICollection<Object> get_Values() { }

	public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

	[NullableContext(2)]
	internal SentryContexts NullIfEmpty() { }

	public override bool Remove(string key) { }

	public override bool Remove(KeyValuePair<String, Object> item) { }

	[NullableContext(2)]
	internal void ReplaceWith(SentryContexts contexts) { }

	[NullableContext(2)]
	public void set_Feedback(SentryFeedback value) { }

	public override void set_Item(string key, object value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(string key, out object value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

