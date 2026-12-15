namespace Game.Global.StreamerMode;

public class StreamerModeGlobalUpdater : IDisposableUpdater, IUpdater, IDisposable
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private StreamerSoftwareClientUpdater _softwareClientUpdater; //Field offset: 0x18
	private StreamerSoftware _streamerSoftware; //Field offset: 0x20
	private string _ip; //Field offset: 0x28
	private string _port; //Field offset: 0x30
	private string _secret; //Field offset: 0x38

	public StreamerModeGlobalUpdater(GlobalModel globalModel) { }

	public override void Dispose() { }

	public override void Update() { }

}

