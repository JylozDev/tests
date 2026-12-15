namespace Game.Battle.Entities.Npc.VigilantNpc;

public class VigilantNpcViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public VigilantNpcViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public VigilantNpcViewUpdater Init(BattleNpcModel battleNpc, GlobalModel globalModel, BattleModel battleModel, PhysicsSceneModel physicsSceneModel, NpcView npcView, VigilantNpcView vigilantView, BattleScreenContent screenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

