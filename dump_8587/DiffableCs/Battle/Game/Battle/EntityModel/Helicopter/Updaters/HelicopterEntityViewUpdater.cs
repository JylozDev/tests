namespace Game.Battle.EntityModel.Helicopter.Updaters;

public class HelicopterEntityViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public LightProbesManager lightProbesManager; //Field offset: 0x10
		public HelicopterEntityView view; //Field offset: 0x18
		public HelicopterClientModel clientModel; //Field offset: 0x20
		public List<ValueTuple`2<LODRule, LODUpdater>> lodUpdaters; //Field offset: 0x28
		public HashSet<ValueTuple`2<LODRule, LODUpdater>> lodModel; //Field offset: 0x30

		public <>c__DisplayClass1_0() { }

		internal float <.ctor>b__0() { }

		internal float <.ctor>b__1() { }

		internal void <.ctor>b__2() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10

	public HelicopterEntityViewUpdater(HelicopterEntityModel entityModel, HelicopterEntityView view, HelicopterViewDescriptions helicopterViewDescriptions, HelicopterSkinViewDescription helicopterSkinViewDescription, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable, GlobalModel globalModel, PhysicsSceneModel physicsSceneModel, RaycastModel raycastModel, BattleModeDescription battleMode, LightProbesManager lightProbesManager) { }

	public override void Update() { }

}

