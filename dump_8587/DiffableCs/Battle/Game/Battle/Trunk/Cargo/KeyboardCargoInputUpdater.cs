namespace Game.Battle.Trunk.Cargo;

public class KeyboardCargoInputUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public KeyboardCargoInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public KeyboardCargoInputUpdater Init(CargoInventoryModel cargoInventoryModel, CargoInventoryTabView cargoInventoryView, GlobalUISoundModel uiSoundModel, InventoryDialogModel inventoryDialogModel, BecomeRobberNotificationModel becomeRobberNotificationModel, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

