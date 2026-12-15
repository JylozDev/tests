namespace Framework.Rpc.Handler;

[Nullable(0)]
[NullableContext(1)]
public class RequestHandler : IHandler<TArguments, IAwaiter`1<IMemoryOwner`1<Byte>>>
{
	private readonly RequestHeader<TDestination, TInput, TOutput> _header; //Field offset: 0x0
	private readonly Func<TArguments, TInput, TOutput> _handler; //Field offset: 0x0
	private readonly IPooledBinaryWriteStream _outputStream; //Field offset: 0x0

	public RequestHandler`4(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, TOutput> handler, IPooledBinaryWriteStream outputStream) { }

	public override IAwaiter<IMemoryOwner`1<Byte>> Handle(IBinaryReadStream inputStream, TArguments arguments) { }

}

