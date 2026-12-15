namespace Game.Global.StreamerMode;

public class EmptyStreamerSoftwareClient : IStreamerSoftwareClient, IDisposable
{

	public EmptyStreamerSoftwareClient() { }

	public override IAwaiter<IEither`2<StreamerSoftwareError, Unit>> Connect(string ip, string port, string secret, CancellationToken cancellationToken) { }

	public override void Dispose() { }

	public override IAwaiter<IEither`2<StreamerSoftwareError, Unit>> SetCaptureAvailable(string sourceName, bool isAvailable, CancellationToken cancellationToken) { }

	private static IAwaiter<IEither`2<StreamerSoftwareError, Unit>> Success() { }

}

