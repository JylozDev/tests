namespace Game.Battle.EntityModel.Container;

public class ContainerDrillSoundUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private ContainerModel _containerModel; //Field offset: 0x20
	private ContainersViewDescriptions _viewDescriptions; //Field offset: 0x28
	private SoundEmitter _soundEmitter; //Field offset: 0x30
	private INow _now; //Field offset: 0x38
	private ContainerEntityView _view; //Field offset: 0x40
	private bool _isDrilling; //Field offset: 0x48
	private IRegisterDisposable _disposable; //Field offset: 0x50

	public ContainerDrillSoundUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public ContainerDrillSoundUpdater Init(ContainerModel containerModel, ContainersViewDescriptions viewDescriptions, SoundEmitter soundEmitter, INow now, ContainerEntityView view) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateDrilling(bool isDrilling) { }

}

