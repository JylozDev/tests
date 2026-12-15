namespace Framework.Rpc.Handlers;

[Nullable(0)]
[NullableContext(1)]
public abstract class Handlers : IHandlers<TArguments, TResult>, IEnumerable
{
	protected readonly IHandler<TArguments, TResult>[] _handlers; //Field offset: 0x0

	protected Handlers`2(byte count) { }

	public override TResult Handle(IBinaryReadStream inputStream, TArguments arguments) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private bool TryGetHandler(byte index, out IHandler<TArguments, TResult>& item) { }

}

