namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderSetEntityViewUpdater : IStoppedUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public BattleModel battleModel; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public ITargetObject targetObject; //Field offset: 0x10
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass1_1() { }

		internal void <.ctor>b__0() { }

	}

	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x10

	public BreakableColliderSetEntityViewUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent content, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent, BreakableColliderSetEntityModel breakableColliderSetEntityModel) { }

	private static ITargetObject CreateRaycastTargetObject(int entityId, TargetObjectView targetObjectView, IEntityModel lootEntityModel) { }

	private IEntityModel GetAutoLootEntity(LocationBreakableCollider locationBreakableCollider, BattleModel battleModel) { }

	public override void Stop() { }

	private static bool TryGetLootInteractPoint(IEntityModel lootEntityModel, out Vector3 interactPoint) { }

	public override void Update() { }

}

