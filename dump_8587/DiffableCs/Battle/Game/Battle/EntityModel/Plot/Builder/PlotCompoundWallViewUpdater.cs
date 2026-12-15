namespace Game.Battle.EntityModel.Plot.Builder;

public class PlotCompoundWallViewUpdater : IUpdater
{
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x10
	private readonly PlotCompoundWallViewDescriptions _plotCompoundWallViewDescriptions; //Field offset: 0x18
	private readonly Vector3 _position; //Field offset: 0x20
	private readonly Quaternion _orientation; //Field offset: 0x2C
	private readonly MapMeshView _mapMeshView; //Field offset: 0x40
	private readonly MinimapRenderersModel _minimapRenderersModel; //Field offset: 0x48
	private readonly LocationPlotsViewsModel _plotsViewModel; //Field offset: 0x50
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x58
	private IDisposableContent<PlotCompoundWallView> _viewDisposableContent; //Field offset: 0x60
	private IDisposableContent<Renderer> _mapDisposableContent; //Field offset: 0x68
	private CompoundWallDescription _description; //Field offset: 0x70
	private Renderer _plotMapRenderer; //Field offset: 0x78
	private bool _isContentLoading; //Field offset: 0x80

	public PlotCompoundWallViewUpdater(BattleModel battleModel, GlobalModel globalModel, PlotSlotModel plotSlotModel, PlotCompoundWallViewDescriptions plotCompoundWallViewDescriptions, PlotSchemeDescription plotSchemeDescription, Vector3 plotPosition, Quaternion plotOrientation, MapMeshView mapMeshView, MinimapRenderersModel minimapRenderersModel, IRegisterDisposable registerDisposable) { }

	private void CreatePlotCompoundWall(CompoundWallDescription description) { }

	private void Dispose() { }

	private bool IsContentLoaded(CompoundWallDescription description) { }

	private void TryAddToCompoundWallLoad(CompoundWallDescription description) { }

	public override void Update() { }

}

