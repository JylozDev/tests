namespace Game.Battle.Entities.FurnitureLoot;

public class FurnitureLootViewUpdater : IUpdater
{
	private const float _randomAngle = 180; //Field offset: 0x0
	private readonly IUpdater _updater; //Field offset: 0x10

	public FurnitureLootViewUpdater(FurnitureLootEntityModel model, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

