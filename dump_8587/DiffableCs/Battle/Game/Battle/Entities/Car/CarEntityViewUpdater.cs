namespace Game.Battle.Entities.Car;

public class CarEntityViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public LightProbesManager lightProbesManager; //Field offset: 0x10
		public CarEntityView view; //Field offset: 0x18
		public BattleModel battleModel; //Field offset: 0x20
		public CarClientModel clientModel; //Field offset: 0x28
		public IBattleEntitiesModel battleEntitiesModel; //Field offset: 0x30
		public CarModel serverModel; //Field offset: 0x38
		public ConstraintIslandModel suspensionConstraintsIslandModel; //Field offset: 0x40
		public List<ValueTuple`2<LODRule, LODUpdater>> lodUpdaters; //Field offset: 0x48
		public HashSet<ValueTuple`2<LODRule, LODUpdater>> lodModel; //Field offset: 0x50

		public <>c__DisplayClass2_0() { }

		internal float <.ctor>b__0() { }

		internal float <.ctor>b__1() { }

		internal float <.ctor>b__2() { }

		internal void <.ctor>b__3() { }

		internal bool <.ctor>b__4() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly ProfilerMarker _marker; //Field offset: 0x18

	public CarEntityViewUpdater(CarEntityModel entityModel, CarEntityView view, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, LightProbesManager lightProbesManager, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

