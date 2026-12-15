namespace Game.Battle.Entities.LocationLootables;

public class LocationLootObjectViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public LocationLootObjectViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LocationLootObjectViewUpdater Init(StaticLootObjectModel staticLootObjectModel, LocationScreenViewModel locationScreenViewModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, BattleModel battleModel, ITargetSubsystem targetSubsystem, PersonalNotificationModel personalNotificationModel, Vector3 lootObjectPosition, Quaternion lootObjectOrientation, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

