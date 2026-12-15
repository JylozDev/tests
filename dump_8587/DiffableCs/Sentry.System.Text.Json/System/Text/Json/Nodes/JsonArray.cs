namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonArray[{List.Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
[Nullable(0)]
[NullableContext(2)]
internal sealed class JsonArray : JsonNode, IList<JsonNode>, ICollection<JsonNode>, IEnumerable<JsonNode>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetValues>d__9 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public JsonArray <>4__this; //Field offset: 0x0
		private Enumerator<JsonNode> <>7__wrap1; //Field offset: 0x0

		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 172
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 173
		}

		[DebuggerHidden]
		public <GetValues>d__9`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{
		[DebuggerDisplay("{Display,nq}")]
		private struct DebugViewItem
		{
			[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
			public JsonNode Value; //Field offset: 0x0

			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			public string Display
			{
				 get { } //Length: 409
			}

			public string get_Display() { }

		}

		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private readonly JsonArray _node; //Field offset: 0x10

		[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
		private DebugViewItem[] Items
		{
			private get { } //Length: 341
		}

		public string Json
		{
			 get { } //Length: 32
		}

		public string Path
		{
			 get { } //Length: 29
		}

		public DebugView(JsonArray node) { }

		private DebugViewItem[] get_Items() { }

		public string get_Json() { }

		public string get_Path() { }

	}

	private Nullable<JsonElement> _jsonElement; //Field offset: 0x20
	private List<JsonNode> _list; //Field offset: 0x38

	public override int Count
	{
		 get { } //Length: 75
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	internal List<JsonNode> List
	{
		internal get { } //Length: 17
	}

	private override bool System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.IsReadOnly
	{
		private get { } //Length: 3
	}

	public JsonArray(Nullable<JsonNodeOptions> options = null) { }

	public JsonArray(JsonNodeOptions options, JsonNode[] items) { }

	public JsonArray(JsonNode[] items) { }

	internal JsonArray(JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	public override void Add(JsonNode item) { }

	[RequiresDynamicCode("Creating JsonValue instances with non-primitive types requires generating code at runtime.")]
	[RequiresUnreferencedCode("Creating JsonValue instances with non-primitive types is not compatible with trimming. It can result in non-primitive types being serialized, which may have their members trimmed.")]
	public void Add(T value) { }

	public override void Clear() { }

	public override bool Contains(JsonNode item) { }

	public static JsonArray Create(JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	internal virtual JsonNode DeepCloneCore() { }

	internal virtual bool DeepEqualsCore(JsonNode node) { }

	private static void DetachParent(JsonNode item) { }

	public override int get_Count() { }

	internal List<JsonNode> get_List() { }

	internal int GetElementIndex(JsonNode node) { }

	public override IEnumerator<JsonNode> GetEnumerator() { }

	internal JsonNode GetItem(int index) { }

	internal virtual void GetPath(List<String> path, JsonNode child) { }

	private void GetUnderlyingRepresentation(out List<JsonNode>& list, out Nullable<JsonElement>& jsonElement) { }

	internal virtual JsonValueKind GetValueKindCore() { }

	[IteratorStateMachine(typeof(<GetValues>d__9`1))]
	[NullableContext(1)]
	public IEnumerable<T> GetValues() { }

	public override int IndexOf(JsonNode item) { }

	private void InitializeFromArray(JsonNode[] items) { }

	private List<JsonNode> InitializeList() { }

	public override void Insert(int index, JsonNode item) { }

	public override bool Remove(JsonNode item) { }

	public override void RemoveAt(int index) { }

	internal void SetItem(int index, JsonNode value) { }

	private override void System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.CopyTo(JsonNode[] array, int index) { }

	private override bool System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.get_IsReadOnly() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[NullableContext(1)]
	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

