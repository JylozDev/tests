namespace Game.Battle.EntityModel.Container;

public class ContainerUnlockSoundUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private ContainerViewDescription _viewDescription; //Field offset: 0x20
	private SoundEmitter _soundEmitter; //Field offset: 0x28
	private ContainerEntityView _view; //Field offset: 0x30
	private ContainerModel _containerModel; //Field offset: 0x38
	private bool _isUnlocked; //Field offset: 0x40

	public ContainerUnlockSoundUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public ContainerUnlockSoundUpdater Init(ContainerEntityView view, ContainerModel containerModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

