namespace Game.Battle.Entities.PlotLoot;

public class PlotLootViewUpdater : IUpdater
{
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public PlotLootViewUpdater(PlotLootModel model, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

