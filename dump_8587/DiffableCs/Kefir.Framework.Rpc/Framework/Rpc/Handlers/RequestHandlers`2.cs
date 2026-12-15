namespace Framework.Rpc.Handlers;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
[NullableContext(1)]
public class RequestHandlers : Handlers<TArguments, IAwaiter`1<IMemoryOwner`1<Byte>>>
{
	private readonly IPooledBinaryWriteStream _outputStream; //Field offset: 0x0

	public RequestHandlers`2(IHeaders<TDestination> headers) { }

	public void Add(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, IAwaiter`1<TOutput>> handler) { }

	public void Add(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, TOutput> handler) { }

}

