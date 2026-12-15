namespace Game.Battle.EntityModel.Plot;

public class LocationPlotViewUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10
	private readonly Renderer _plotMapRenderer; //Field offset: 0x18

	public LocationPlotViewUpdater(PlotSlotModel plotSlotModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

