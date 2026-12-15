namespace Game.Global.StreamerMode;

public interface IStreamerSoftwareClient : IDisposable
{

	public IAwaiter<IEither`2<StreamerSoftwareError, Unit>> Connect(string ip, string port, string secret, CancellationToken cancellationToken) { }

	public IAwaiter<IEither`2<StreamerSoftwareError, Unit>> SetCaptureAvailable(string sourceName, bool isAvailable, CancellationToken cancellationToken) { }

}

