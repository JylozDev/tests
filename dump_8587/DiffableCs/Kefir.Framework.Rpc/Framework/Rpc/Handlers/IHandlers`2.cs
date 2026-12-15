namespace Framework.Rpc.Handlers;

[NullableContext(2)]
public interface IHandlers
{

	[NullableContext(1)]
	public TResult Handle(IBinaryReadStream inputStream, TArguments arguments) { }

}

