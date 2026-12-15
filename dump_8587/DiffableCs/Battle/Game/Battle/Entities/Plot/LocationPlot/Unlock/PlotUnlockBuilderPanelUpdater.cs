namespace Game.Battle.Entities.Plot.LocationPlot.Unlock;

public class PlotUnlockBuilderPanelUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public IDisposableContent<PlotUnlockBuilderView> viewContent; //Field offset: 0x10
		public PlotUnlockBuilderPanelUpdater <>4__this; //Field offset: 0x18
		public RentSignModel rentSignColliderModel; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		internal void <CreateView>b__0() { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x20
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x28
	private readonly int _spotIndex; //Field offset: 0x30
	private IRegisterDisposable _viewRegisterDisposable; //Field offset: 0x38
	private PlotUnlockBuilderView _view; //Field offset: 0x40

	public PlotUnlockBuilderPanelUpdater(GlobalModel globalModel, BattleModel battleModel, int spotIndex, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	private void CreateView() { }

	private void DestroyView() { }

	public override void Update() { }

}

