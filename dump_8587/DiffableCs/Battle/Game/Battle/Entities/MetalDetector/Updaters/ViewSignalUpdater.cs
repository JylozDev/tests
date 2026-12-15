namespace Game.Battle.Entities.MetalDetector.Updaters;

public class ViewSignalUpdater : IUpdater
{
	private readonly MetalDetectorEntityView _metalDetectorView; //Field offset: 0x10
	private readonly MetalDetectorClientModel _clientModel; //Field offset: 0x18
	private bool _isSignal; //Field offset: 0x20

	public ViewSignalUpdater(MetalDetectorEntityView metalDetectorView, MetalDetectorClientModel clientModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

	private void UpdateViewSignal() { }

}

