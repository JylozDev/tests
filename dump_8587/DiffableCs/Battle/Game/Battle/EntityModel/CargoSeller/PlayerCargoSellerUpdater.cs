namespace Game.Battle.EntityModel.CargoSeller;

public class PlayerCargoSellerUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public PlayerCargoSellerUpdater(IRoomConnections roomConnections, ITargetSubsystem targetSubsystem, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, GlobalModel globalModel, GlobalLocalizationKeys globalLocalizationKeys, BattleModeDescription battleMode, InputActions inputActions, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

