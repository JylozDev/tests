namespace Game.Battle.Entities.Plot;

public class MainBuildingModelUpdater : IClientUpdater
{
	private readonly IMainBuildingModel _modelMainBuilding; //Field offset: 0x10
	private readonly ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x18
	private readonly PlotModel _plotModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28

	public MainBuildingModelUpdater(PlotEntityModel entityModel, BattleModel battleModel) { }

	public override void Update() { }

}

