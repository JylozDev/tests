namespace Game.Battle.Entities.Plot.LocationPlot.Unlock;

public class PlotUnlockBuilderPanelsUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x28
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x30
	private readonly IRegisterDisposable _viewRegisterDisposable; //Field offset: 0x38
	private bool _isInited; //Field offset: 0x40
	private CompositeUpdater _updater; //Field offset: 0x48

	public PlotUnlockBuilderPanelsUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

