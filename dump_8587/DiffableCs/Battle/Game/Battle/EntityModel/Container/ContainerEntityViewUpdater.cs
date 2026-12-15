namespace Game.Battle.EntityModel.Container;

public class ContainerEntityViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public Marker3DIconModel marker3dModel; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal void <Init>b__0() { }

	}

	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x20

	public ContainerEntityViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public ContainerEntityViewUpdater Init(ContainerEntityModel entityModel, LocationContainerEntityView locationContainer, GlobalModel globalModel, BattleModel battleModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, LocationScreenViewModel locationScreenViewModel, InputActions inputActions, IRoomConnection roomConnection, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

