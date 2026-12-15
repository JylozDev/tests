namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal class RedactedHeaders : IDictionary<String, String>, ICollection<KeyValuePair`2<String, String>>, IEnumerable<KeyValuePair`2<String, String>>, IEnumerable
{
	private static readonly String[] SensitiveKeys; //Field offset: 0x0
	private readonly Dictionary<String, String> _inner; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 68
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public override string Item
	{
		 get { } //Length: 83
		 set { } //Length: 149
	}

	public override ICollection<String> Keys
	{
		 get { } //Length: 68
	}

	public override ICollection<String> Values
	{
		 get { } //Length: 68
	}

	private static RedactedHeaders() { }

	public RedactedHeaders() { }

	public override void Add(string key, string value) { }

	public override void Add(KeyValuePair<String, String> item) { }

	public override void Clear() { }

	public override bool Contains(KeyValuePair<String, String> item) { }

	public override bool ContainsKey(string key) { }

	public override void CopyTo(KeyValuePair<String, String>[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override string get_Item(string key) { }

	public override ICollection<String> get_Keys() { }

	public override ICollection<String> get_Values() { }

	public override IEnumerator<KeyValuePair`2<String, String>> GetEnumerator() { }

	public static RedactedHeaders op_Implicit(Dictionary<String, String> source) { }

	private static string Redact(string key, string value) { }

	public override bool Remove(string key) { }

	public override bool Remove(KeyValuePair<String, String> item) { }

	public override void set_Item(string key, string value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(string key, out string value) { }

}

