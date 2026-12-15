namespace Game.Battle.EntityModel.Plot.Builder;

public class PlotMainBuildingViewUpdater : IUpdater
{
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x10
	private readonly PlotMainBuildingViewDescriptions _plotMainBuildingViewDescriptions; //Field offset: 0x18
	private readonly Vector3 _position; //Field offset: 0x20
	private readonly Quaternion _orientation; //Field offset: 0x2C
	private readonly MapMeshView _mapMeshView; //Field offset: 0x40
	private readonly MinimapRenderersModel _minimapRenderersModel; //Field offset: 0x48
	private readonly LocationPlotsViewsModel _plotsViewModel; //Field offset: 0x50
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x58
	private readonly LocationSoundsModel _locationSoundsModel; //Field offset: 0x60
	private readonly RenderersCullingRoomsViewModel _renderersCullingRoomsViewModel; //Field offset: 0x68
	private IDisposableContent<PlotMainBuildingView> _viewContent; //Field offset: 0x70
	private MainBuildingDescription _description; //Field offset: 0x78
	private IDisposableContent<Renderer> _mapDispose; //Field offset: 0x80
	private Renderer _plotMapRenderer; //Field offset: 0x88
	private bool _isContentLoading; //Field offset: 0x90
	private bool _needDispose; //Field offset: 0x91

	public PlotMainBuildingViewUpdater(BattleModel battleModel, GlobalModel globalModel, PlotSlotModel plotSlotModel, PlotMainBuildingViewDescriptions plotMainBuildingViewDescriptions, PlotSchemeDescription plotSchemeDescription, Vector3 plotPosition, Quaternion plotOrientation, MapMeshView mapMeshView, MinimapRenderersModel minimapRenderersModel, RenderersCullingRoomsViewModel renderersCullingRoomsViewModel, IRegisterDisposable registerDisposable) { }

	private void CreateMainBuilder(MainBuildingDescription description) { }

	private void Dispose() { }

	private bool IsContentLoaded(MainBuildingDescription description) { }

	private void TryAddToMainBuilderLoad(MainBuildingDescription description) { }

	public override void Update() { }

}

