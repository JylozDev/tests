namespace Framework.Rpc.Handler;

[NullableContext(2)]
public interface IHandler
{

	[NullableContext(1)]
	public TResult Handle(IBinaryReadStream inputStream, TArguments arguments) { }

}

