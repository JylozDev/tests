namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
internal class GraphQLRequestContent
{
	[Nullable(1)]
	private static readonly Regex Expression; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(1)]
	private readonly IReadOnlyDictionary<String, Object> <Items>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <RequestContent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Query>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <OperationName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <OperationType>k__BackingField; //Field offset: 0x30

	[Nullable(1)]
	private IReadOnlyDictionary<String, Object> Items
	{
		[CompilerGenerated]
		[NullableContext(1)]
		private get { } //Length: 5
	}

	public string OperationName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string OperationType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Query
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal string RequestContent
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	[Nullable(1)]
	private static JsonSerializerOptions SerializerOptions
	{
		[NullableContext(1)]
		private get { } //Length: 188
	}

	private static GraphQLRequestContent() { }

	public GraphQLRequestContent(string requestContent, SentryOptions options = null) { }

	[CompilerGenerated]
	[NullableContext(1)]
	private IReadOnlyDictionary<String, Object> get_Items() { }

	[CompilerGenerated]
	public string get_OperationName() { }

	[CompilerGenerated]
	public string get_OperationType() { }

	[CompilerGenerated]
	public string get_Query() { }

	[CompilerGenerated]
	internal string get_RequestContent() { }

	[NullableContext(1)]
	private static JsonSerializerOptions get_SerializerOptions() { }

	[NullableContext(1)]
	public string OperationNameOrFallback() { }

	[NullableContext(1)]
	public string OperationTypeOrFallback() { }

}

