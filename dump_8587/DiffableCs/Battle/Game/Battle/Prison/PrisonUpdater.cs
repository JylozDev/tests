namespace Game.Battle.Prison;

public class PrisonUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public PrisonUpdater(GlobalModel globalModel, BattleModel battleModel, IRoomConnection userRoomConnection, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, NetworkStatusModel networkStatusModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, ReputationNewAwardModel reputationNewAwardModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

