namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonObject[{Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
[Nullable(0)]
[NullableContext(1)]
public sealed class JsonObject : JsonNode, IDictionary<String, JsonNode>, ICollection<KeyValuePair`2<String, JsonNode>>, IEnumerable<KeyValuePair`2<String, JsonNode>>, IEnumerable, IList<KeyValuePair`2<String, JsonNode>>
{
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{

	}

	private Nullable<JsonElement> _jsonElement; //Field offset: 0x20
	private OrderedDictionary<String, JsonNode> _dictionary; //Field offset: 0x38

	public override int Count
	{
		 get { } //Length: 75
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private OrderedDictionary<String, JsonNode> Dictionary
	{
		private get { } //Length: 17
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.Keys
	{
		private get { } //Length: 86
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private override ICollection<JsonNode> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.Values
	{
		private get { } //Length: 86
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
	private override KeyValuePair<String, JsonNode> System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.Item
	{
		private get { } //Length: 131
		private set { } //Length: 378
	}

	public JsonObject(Nullable<JsonNodeOptions> options = null) { }

	internal JsonObject(JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	public override void Add(KeyValuePair<String, JsonNode> property) { }

	public override void Add(string propertyName, JsonNode value) { }

	public override void Clear() { }

	public override bool ContainsKey(string propertyName) { }

	private static OrderedDictionary<String, JsonNode> CreateDictionary(Nullable<JsonNodeOptions> options, int capacity = 0) { }

	private void DetachParent(JsonNode item) { }

	public override int get_Count() { }

	private OrderedDictionary<String, JsonNode> get_Dictionary() { }

	public KeyValuePair<String, JsonNode> GetAt(int index) { }

	public override IEnumerator<KeyValuePair`2<String, JsonNode>> GetEnumerator() { }

	internal JsonNode GetItem(string propertyName) { }

	virtual JsonNode GetItem(int index) { }

	private void GetUnderlyingRepresentation(out OrderedDictionary<String, JsonNode>& dictionary, out Nullable<JsonElement>& jsonElement) { }

	virtual JsonValueKind GetValueKindCore() { }

	private OrderedDictionary<String, JsonNode> InitializeDictionary() { }

	public void Insert(int index, string propertyName, JsonNode value) { }

	public override bool Remove(string propertyName) { }

	public void RemoveAt(int index) { }

	public void SetAt(int index, string propertyName, JsonNode value) { }

	[NullableContext(2)]
	public void SetAt(int index, JsonNode value) { }

	internal void SetItem(string propertyName, JsonNode value) { }

	virtual void SetItem(int index, JsonNode value) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.Contains(KeyValuePair<String, JsonNode> item) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.CopyTo(KeyValuePair<String, JsonNode>[] array, int index) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.Remove(KeyValuePair<String, JsonNode> item) { }

	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.get_Keys() { }

	private override ICollection<JsonNode> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.get_Values() { }

	private override bool System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.TryGetValue(string propertyName, out JsonNode jsonNode) { }

	private override KeyValuePair<String, JsonNode> System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.get_Item(int index) { }

	private override int System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.IndexOf(KeyValuePair<String, JsonNode> item) { }

	private override void System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.Insert(int index, KeyValuePair<String, JsonNode> item) { }

	private override void System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.RemoveAt(int index) { }

	private override void System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.set_Item(int index, KeyValuePair<String, JsonNode> value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryAdd(string propertyName, JsonNode value, out int index) { }

	public bool TryAdd(string propertyName, JsonNode value) { }

	public bool TryGetPropertyValue(string propertyName, out JsonNode jsonNode, out int index) { }

	public bool TryGetPropertyValue(string propertyName, out JsonNode jsonNode) { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

