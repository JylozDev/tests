namespace Game.Battle.EntityModel.Car;

public class CarEntityModelUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public CarClientModel clientModel; //Field offset: 0x10
		public ValueTuple<LODRule, LODUpdater>[] updaters; //Field offset: 0x18
		public HashSet<ValueTuple`2<LODRule, LODUpdater>> lodControllerModel; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal float <.ctor>b__0() { }

		internal float <.ctor>b__1() { }

		internal float <.ctor>b__2() { }

		internal void <.ctor>b__3() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly IUpdater _carSlidingSpeedUpdater; //Field offset: 0x18

	public CarEntityModelUpdater(CarEntityModel entityModel, IBattleEntityDataModels battleEntityDataModels, TimeModel time, BattleScreenContent content, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

