namespace Game.Battle.Entities.Plot;

public class PlotDefenseBlockViewUpdater : IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public PlotDefenseBlockViewUpdater(DefenseBlockPublicModel defenseBlock, PlotDefenseBlockView view, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable disposable, bool firstLookPresentation, bool isPlayerOwner) { }

	public override void Update() { }

}

