namespace Game.Battle.Inventory;

public class TakeAllButtonKeyboardViewUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public TakeAllButtonKeyboardViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TakeAllButtonKeyboardViewUpdater Init(BusySlotsModel busySlotsModel, InputAction action, HoldPointerButtonView holdPointerButtonView, CompositeButtonView compositeButtonView, IRevealContainerModel revealContainerModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, Func<Boolean> isCorrectTab) { }

	protected virtual void OnUpdate() { }

}

