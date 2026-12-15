namespace Game.Battle.Entities.Building.Updaters;

public class LootObjectViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public LootObjectViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootObjectViewUpdater Init(StaticLootObjectModel staticLootObjectModel, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, BattleModel battleModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, Vector3 lootObjectPosition, Quaternion lootObjectOrientation, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

