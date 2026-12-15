namespace Game.Battle.Entities.BuyerEntity;

public class BattleBuyerUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public BattleBuyerUpdater(BuyerPrivateEntityModel buyerEntityModel, GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, RegisterDisposable registerDisposable) { }

	public override void Update() { }

}

