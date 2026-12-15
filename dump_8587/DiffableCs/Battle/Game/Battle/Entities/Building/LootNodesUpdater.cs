namespace Game.Battle.Entities.Building;

public class LootNodesUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public LootNodesUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootNodesUpdater Init(LocationBuildingDescription locationBuildingDescription, LootNodesModel lootNodes, LocationScreenViewModel locationScreenViewModel, SoundEmitter soundEmitter, LocalizationKeys keys, BattleModel battleModel, PersonalNotificationModel notificationModel, ITargetSubsystem targetSubsystem, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, BattleScreenContent content) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

