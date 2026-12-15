namespace Game.Battle.EntityModel.Plot;

public class BattleLocationPlotUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x20
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private readonly IRoomConnection _roomConnection; //Field offset: 0x38
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x40
	private IRegisterDisposable _plotRegisterDisposable; //Field offset: 0x48
	private int _spotIndex; //Field offset: 0x50
	private bool _isPlotExists; //Field offset: 0x54
	private IUpdater _plotUpdater; //Field offset: 0x58

	public BattleLocationPlotUpdater(GlobalModel globalModel, BattleModel battleModel, PlotSlotModel plotSlotModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRoomConnection roomConnection, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	private void TryAddPlot() { }

	private void TryDisposePlot() { }

	public override void Update() { }

}

