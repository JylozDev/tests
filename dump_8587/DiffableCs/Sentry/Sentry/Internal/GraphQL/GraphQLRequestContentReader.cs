namespace Sentry.Internal.GraphQL;

[Nullable(0)]
[NullableContext(1)]
internal static class GraphQLRequestContentReader
{
	private const string OperationNameKey = "operationName"; //Field offset: 0x0
	private const string QueryKey = "query"; //Field offset: 0x0

	public static IReadOnlyDictionary<String, Object> Read(string requestContent) { }

}

