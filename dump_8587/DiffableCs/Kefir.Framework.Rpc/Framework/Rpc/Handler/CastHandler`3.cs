namespace Framework.Rpc.Handler;

[Nullable(0)]
[NullableContext(1)]
public class CastHandler : IHandler<TArguments, Unit>
{
	private readonly CastHeader<TDestination, TInput> _header; //Field offset: 0x0
	private readonly Action<TArguments, TInput> _handler; //Field offset: 0x0

	public CastHandler`3(CastHeader<TDestination, TInput> header, Action<TArguments, TInput> handler) { }

	public override Unit Handle(IBinaryReadStream inputStream, TArguments arguments) { }

}

