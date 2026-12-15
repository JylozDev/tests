namespace Framework.Rpc.Headers;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class RequestHeaders : Headers<TDestination>
{

	public RequestHeaders`1() { }

	public RequestHeader<TDestination, TInput, TOutput> Add(ISerializer<TInput> input, ISerializer<TOutput> output) { }

}

