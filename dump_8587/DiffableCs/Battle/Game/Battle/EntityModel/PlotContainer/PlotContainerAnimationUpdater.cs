namespace Game.Battle.EntityModel.PlotContainer;

public class PlotContainerAnimationUpdater : IUpdater
{
	private readonly PlotContainerModel _plotContainerModel; //Field offset: 0x10
	private readonly BreachStateEntityModel _breachStateEntityModel; //Field offset: 0x18
	private readonly PlotContainerView _plotContainerView; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28

	public PlotContainerAnimationUpdater(PlotContainerModel plotContainerModel, BreachStateEntityModel breachStateEntityModel, PlotContainerView plotContainerView) { }

	private bool IsPlotContainerOpened() { }

	public override void Update() { }

}

