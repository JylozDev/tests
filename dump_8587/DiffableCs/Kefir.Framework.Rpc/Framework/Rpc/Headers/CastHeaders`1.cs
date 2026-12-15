namespace Framework.Rpc.Headers;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class CastHeaders : Headers<TDestination>
{

	public CastHeaders`1() { }

	public CastHeader<TDestination, TInput> Add(ISerializer<TInput> input) { }

}

