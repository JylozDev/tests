namespace Game.Battle.Entities.Plot.Builder;

public class ArchitectTableUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly PlotEntityModel _plotEntityModel; //Field offset: 0x20
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x38
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x40
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x48
	private readonly ArchitectTableModel _architectTableModel; //Field offset: 0x50
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x58
	private readonly PlotSchemeViewDescription _plotSchemeViewDescription; //Field offset: 0x60
	private readonly MinimapRenderersModel _minimapRenderersModel; //Field offset: 0x68
	private PlotView _plotView; //Field offset: 0x70
	private Renderer _plotMapRenderer; //Field offset: 0x78
	private IDisposableContent<PlotView> _plotContent; //Field offset: 0x80
	private IDisposableContent<Renderer> _plotMapContent; //Field offset: 0x88
	private bool _isSet; //Field offset: 0x90
	private bool _isContentLoading; //Field offset: 0x91

	public ArchitectTableUpdater(GlobalModel globalModel, BattleModel battleModel, PlotEntityModel plotEntityModel, PlotSlotModel plotSlotModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	private void Create() { }

	private void Dispose() { }

	private bool IsContentLoaded() { }

	private void ShowView() { }

	private void TryAddToArchitectTableLoad() { }

	public override void Update() { }

}

