namespace Game.Battle.EntityModel.Container;

public class ContainerUnlockAnimationUpdater : UpdaterPoolItem, IStoppedUpdater, IUpdater
{
	private IPrimitiveModel<UnlockStateDescription> _unlockState; //Field offset: 0x20
	private ContainerAnimationView _animationView; //Field offset: 0x28
	private bool _isUnlocked; //Field offset: 0x30

	public ContainerUnlockAnimationUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ContainerUnlockAnimationUpdater Init(IPrimitiveModel<UnlockStateDescription> unlockState, ContainerAnimationView animationView) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

