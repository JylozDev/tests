namespace Game.Battle.Entities.Npc;

public class BattleNpcUpdater : UpdaterPoolItem, IStoppedUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public LocationBankManagerDescription bankManager; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <Init>b__0() { }

	}

	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20
	private IStoppedUpdater _vigilantUpdater; //Field offset: 0x28

	public BattleNpcUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public BattleNpcUpdater Init(BattleModel battleModel, PhysicsSceneModel physicsSceneModel, NpcView view, BattleNpcModel npcModel, GlobalModel globalModel, InputActions inputActions, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRoomConnection roomConnection, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

