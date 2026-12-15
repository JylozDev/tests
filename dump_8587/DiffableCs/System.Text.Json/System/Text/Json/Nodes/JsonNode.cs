namespace System.Text.Json.Nodes;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public abstract class JsonNode
{
	static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	private JsonNode _parent; //Field offset: 0x10
	private Nullable<JsonNodeOptions> _options; //Field offset: 0x18

	[Nullable(2)]
	public override JsonNode Item
	{
		[NullableContext(2)]
		 get { } //Length: 20
		[NullableContext(2)]
		 set { } //Length: 20
	}

	[Nullable(2)]
	public override JsonNode Item
	{
		 get { } //Length: 250
		 set { } //Length: 394
	}

	public Nullable<JsonNodeOptions> Options
	{
		 get { } //Length: 75
	}

	[Nullable(2)]
	public internal JsonNode Parent
	{
		[NullableContext(2)]
		 get { } //Length: 5
		internal set { } //Length: 13
	}

	private static JsonNode() { }

	internal JsonNode(Nullable<JsonNodeOptions> options = null) { }

	public JsonObject AsObject() { }

	internal void AssignParent(JsonNode parent) { }

	public override JsonNode get_Item(string propertyName) { }

	[NullableContext(2)]
	public override JsonNode get_Item(int index) { }

	public Nullable<JsonNodeOptions> get_Options() { }

	[NullableContext(2)]
	public JsonNode get_Parent() { }

	override JsonNode GetItem(int index) { }

	public override T GetValue() { }

	public JsonValueKind GetValueKind() { }

	abstract JsonValueKind GetValueKindCore() { }

	[NullableContext(2)]
	public override void set_Item(int index, JsonNode value) { }

	public override void set_Item(string propertyName, JsonNode value) { }

	internal void set_Parent(JsonNode value) { }

	override void SetItem(int index, JsonNode node) { }

	public virtual string ToString() { }

	public abstract void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

