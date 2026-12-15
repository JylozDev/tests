namespace Game.Battle.EntityModel.Plot.Builder;

public class PlotOutbuildingViewUpdater : IUpdater
{
	private readonly ScopesLoadingModel _outbuildingsLoadingModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly OutbuildingSlotDescription _slotDescription; //Field offset: 0x20
	private readonly PlotOutbuildingSlotModel _slotModel; //Field offset: 0x28
	private readonly PlotOutbuildingViewDescriptions _plotOutbuildingViewDescriptions; //Field offset: 0x30
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x38
	private readonly Vector3 _position; //Field offset: 0x40
	private readonly Quaternion _orientation; //Field offset: 0x4C
	private readonly MapMeshView _mapMeshView; //Field offset: 0x60
	private readonly MinimapRenderersModel _minimapRenderersModel; //Field offset: 0x68
	private readonly LocationPlotsViewsModel _plotsViewModel; //Field offset: 0x70
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x78
	private readonly LocationSoundsModel _locationSoundsModel; //Field offset: 0x80
	private readonly RenderersCullingRoomsViewModel _renderersCullingRoomsViewModel; //Field offset: 0x88
	private readonly List<IUpdater> _updaters; //Field offset: 0x90
	private IDisposableContent<PlotOutbuildingView> _viewContent; //Field offset: 0x98
	private OutbuildingDescription _description; //Field offset: 0xA0
	private IDisposableContent<Renderer> _mapDispose; //Field offset: 0xA8
	private Renderer _plotMapRenderer; //Field offset: 0xB0
	private PlotOutbuildingViewDescription _outbuildingViewDescription; //Field offset: 0xB8
	private IRegisterDisposable _methLaboratoryDispose; //Field offset: 0xC0

	public PlotOutbuildingViewUpdater(GlobalModel globalModel, OutbuildingSlotDescription slotDescription, PlotOutbuildingSlotModel slotModel, PlotOutbuildingViewDescriptions plotOutbuildingViewDescriptions, IRegisterDisposable registerDisposable, Vector3 position, Quaternion orientation, MapMeshView mapMeshView, MinimapRenderersModel minimapRenderersModel, LocationPlotsViewsModel plotsViewModel, PlotSlotModel plotSlotModel, LocationSoundsModel locationSoundsModel, RenderersCullingRoomsViewModel renderersCullingRoomsViewModel) { }

	private void Dispose() { }

	private void GenerateViews() { }

	public override void Update() { }

}

