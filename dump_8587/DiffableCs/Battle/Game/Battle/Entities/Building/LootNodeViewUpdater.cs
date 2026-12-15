namespace Game.Battle.Entities.Building;

public class LootNodeViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public LootNodeViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootNodeViewUpdater Init(LootNodeModel lootNodeModel, LootNodeViewDescriptions viewDescriptions, LootNodeView view, SoundEmitter soundEmitter, HintTipKeys hintTipKeys, UnavailableTargetActionsKeys unavailableKeys, NotificationError notificationError, PersonalNotificationModel notificationModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, BattleScreenContent content) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

