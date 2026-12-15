namespace Game;

public interface IServerAdapter : IDisposableUpdater, IUpdater, IDisposable
{

	public ServerConnectionContext CreateServerConnection() { }

}

