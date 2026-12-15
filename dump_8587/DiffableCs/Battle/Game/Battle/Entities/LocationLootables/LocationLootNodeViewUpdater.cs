namespace Game.Battle.Entities.LocationLootables;

public class LocationLootNodeViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public LocationLootNodeViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LocationLootNodeViewUpdater Init(LootNodeModel lootNodeModel, LootNodeView view, BattleScreenContent battleScreenContent, PersonalNotificationModel notificationModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

