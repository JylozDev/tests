namespace Network.Connection;

public interface IPeerConnection : IRoomConnection
{

	public IAwaiter<IEither`2<IValue, IValue>> Authorize(string destination, string peer, string token) { }

	public IAwaiter<IEither`2<Int32, Unit>> Connect(IPAddress address, int port, int rtt) { }

}

