namespace Game.Battle.Entities.SafeDoor.ClosePanel;

public class SafeClosePanelSoundUpdater : IStoppedUpdater
{
	private readonly SafeClosePanelModel _safeClosePanelModel; //Field offset: 0x10
	private readonly SafeClosePanelView _view; //Field offset: 0x18
	private readonly IComponentInstantiateContent<SoundEmitterView> _soundEmitterContent; //Field offset: 0x20
	private readonly SafeDoorViewDescription _safeDoorViewDescription; //Field offset: 0x28
	private IDisposableContent<SoundEmitterView> _soundEmitter; //Field offset: 0x30
	private bool _isInProcess; //Field offset: 0x38

	public SafeClosePanelSoundUpdater(SafeClosePanelModel safeClosePanelModel, SafeClosePanelView view, IComponentInstantiateContent<SoundEmitterView> soundEmitterContent, SafeDoorViewDescription safeDoorViewDescription, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateInProgress(bool isInProcess) { }

}

