namespace Game.Battle.Entities.MetalDetector.Updaters;

public class ClientModelSignalUpdater : IUpdater
{
	private const long _defaultEndTs = 0; //Field offset: 0x0
	private const long _signalOperationTime = 1500; //Field offset: 0x0
	private readonly MetalDetectorModel _serverModel; //Field offset: 0x10
	private readonly MetalDetectorClientModel _clientModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private bool _isSignaling; //Field offset: 0x28
	private long _endTs; //Field offset: 0x30

	public ClientModelSignalUpdater(MetalDetectorModel serverModel, MetalDetectorClientModel clientModel, INow now) { }

	public override void Update() { }

}

