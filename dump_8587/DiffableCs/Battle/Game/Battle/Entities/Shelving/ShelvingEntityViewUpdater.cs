namespace Game.Battle.Entities.Shelving;

public class ShelvingEntityViewUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public ShelvingEntityViewUpdater(ShelvingModel shelvingModel, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, ShelvingEntityView view, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

