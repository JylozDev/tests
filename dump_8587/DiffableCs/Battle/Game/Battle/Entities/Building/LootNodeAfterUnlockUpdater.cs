namespace Game.Battle.Entities.Building;

public class LootNodeAfterUnlockUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private BattleInputModel _battleInputModel; //Field offset: 0x28
	private LootNodeModel _lootNodeModel; //Field offset: 0x30
	private SoundEmitter _soundEmitter; //Field offset: 0x38
	private Transform _afterUnlockEventTransform; //Field offset: 0x40
	private Event _openAfterUnlockEvent; //Field offset: 0x48
	private bool _isInProcess; //Field offset: 0x50

	public LootNodeAfterUnlockUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootNodeAfterUnlockUpdater Init(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, LootNodeModel lootNodeModel, SoundEmitter soundEmitter, Event openAfterUnlockEvent, Transform afterUnlockEventTransform) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

