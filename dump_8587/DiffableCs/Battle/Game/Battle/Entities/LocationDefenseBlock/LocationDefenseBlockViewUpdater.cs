namespace Game.Battle.Entities.LocationDefenseBlock;

public class LocationDefenseBlockViewUpdater : IUpdater
{
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public LocationDefenseBlockViewUpdater(DefenseBlockModel defenseBlockModel, LocationDefenseBlockEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

