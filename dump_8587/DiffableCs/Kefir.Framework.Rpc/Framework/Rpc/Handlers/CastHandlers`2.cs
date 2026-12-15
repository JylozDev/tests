namespace Framework.Rpc.Handlers;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CastHandlers : Handlers<TArguments, Unit>
{

	public CastHandlers`2(IHeaders<TDestination> headers) { }

	public void Add(CastHeader<TDestination, TInput> header, Action<TArguments, TInput> handler) { }

}

