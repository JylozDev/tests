namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonObject[{Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
[Nullable(0)]
[NullableContext(1)]
internal sealed class JsonObject : JsonNode, IDictionary<String, JsonNode>, ICollection<KeyValuePair`2<String, JsonNode>>, IEnumerable<KeyValuePair`2<String, JsonNode>>, IEnumerable
{
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{
		[DebuggerDisplay("{Display,nq}")]
		private struct DebugViewProperty
		{
			[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
			public JsonNode Value; //Field offset: 0x0
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			public string PropertyName; //Field offset: 0x8

			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			public string Display
			{
				 get { } //Length: 505
			}

			public string get_Display() { }

		}

		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private readonly JsonObject _node; //Field offset: 0x10

		[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
		private DebugViewProperty[] Items
		{
			private get { } //Length: 754
		}

		public string Json
		{
			 get { } //Length: 32
		}

		public string Path
		{
			 get { } //Length: 29
		}

		public DebugView(JsonObject node) { }

		private DebugViewProperty[] get_Items() { }

		public string get_Json() { }

		public string get_Path() { }

	}

	private Nullable<JsonElement> _jsonElement; //Field offset: 0x20
	private JsonPropertyDictionary<JsonNode> _dictionary; //Field offset: 0x38

	public override int Count
	{
		 get { } //Length: 86
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	internal JsonPropertyDictionary<JsonNode> Dictionary
	{
		internal get { } //Length: 17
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

	public JsonObject(Nullable<JsonNodeOptions> options = null) { }

	public JsonObject(IEnumerable<KeyValuePair`2<String, JsonNode>> properties, Nullable<JsonNodeOptions> options = null) { }

	internal JsonObject(JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	public override void Add(KeyValuePair<String, JsonNode> property) { }

	public override void Add(string propertyName, JsonNode value) { }

	public override void Clear() { }

	public override bool ContainsKey(string propertyName) { }

	[NullableContext(2)]
	public static JsonObject Create(JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	internal virtual JsonNode DeepCloneCore() { }

	internal virtual bool DeepEqualsCore(JsonNode node) { }

	private void DetachParent(JsonNode item) { }

	public override int get_Count() { }

	internal JsonPropertyDictionary<JsonNode> get_Dictionary() { }

	public override IEnumerator<KeyValuePair`2<String, JsonNode>> GetEnumerator() { }

	internal JsonNode GetItem(string propertyName) { }

	internal virtual void GetPath(List<String> path, JsonNode child) { }

	internal string GetPropertyName(JsonNode node) { }

	private void GetUnderlyingRepresentation(out JsonPropertyDictionary<JsonNode>& dictionary, out Nullable<JsonElement>& jsonElement) { }

	internal virtual JsonValueKind GetValueKindCore() { }

	private JsonPropertyDictionary<JsonNode> InitializeDictionary() { }

	public override bool Remove(string propertyName) { }

	internal void SetItem(string propertyName, JsonNode value) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.Contains(KeyValuePair<String, JsonNode> item) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.CopyTo(KeyValuePair<String, JsonNode>[] array, int index) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.Remove(KeyValuePair<String, JsonNode> item) { }

	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.get_Keys() { }

	private override ICollection<JsonNode> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.get_Values() { }

	private override bool System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.TryGetValue(string propertyName, out JsonNode jsonNode) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetPropertyValue(string propertyName, out JsonNode jsonNode) { }

	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

