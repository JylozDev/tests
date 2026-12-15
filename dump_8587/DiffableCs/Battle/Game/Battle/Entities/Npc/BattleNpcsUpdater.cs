namespace Game.Battle.Entities.Npc;

public class BattleNpcsUpdater : UpdaterPoolItem, IStoppedUpdater, IUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public BattleNpcsUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BattleNpcsUpdater Init(BattleModel battleModel, IEnumerable<BattleNpcModel> battleNpcsModel, PhysicsSceneModel physicsSceneModel, InputActions inputActions, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

