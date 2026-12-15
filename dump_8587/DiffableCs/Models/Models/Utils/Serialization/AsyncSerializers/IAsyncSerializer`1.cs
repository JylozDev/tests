namespace Models.Utils.Serialization.AsyncSerializers;

public interface IAsyncSerializer : ISerializer<T>
{

	public IAwaiter<IEither`2<Unit, T>> TryGetAsync(IBinaryReadStream stream) { }

}

