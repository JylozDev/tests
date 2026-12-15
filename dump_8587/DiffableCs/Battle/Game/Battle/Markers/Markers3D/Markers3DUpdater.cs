namespace Game.Battle.Markers.Markers3D;

public class Markers3DUpdater : IUpdater
{
	private const int _markers3DGridCellSize = 30; //Field offset: 0x0
	private const int _markers3DGridGetRadius = 45; //Field offset: 0x0
	private readonly Markers3DModel _markers3DModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private readonly IRegularGrid _regularGrid; //Field offset: 0x38
	private readonly Dictionary<Marker3DModel, Int32> _markers; //Field offset: 0x40
	private readonly Dictionary<Marker3DModel, Int32> _dynamicMarkers; //Field offset: 0x48
	private readonly Dictionary<Int32, Marker3DModel> _indexes; //Field offset: 0x50
	private readonly Dictionary<Marker3DModel, Marker3DUpdater> _updaters; //Field offset: 0x58
	private readonly Dictionary<Marker3DModel, IDisposable> _contents; //Field offset: 0x60
	private readonly Dictionary<Marker3DModel, Marker3DView> _views; //Field offset: 0x68
	private readonly List<Int32> _activeIndexes; //Field offset: 0x70
	private readonly HashSet<Int32> _deactivatedIndexes; //Field offset: 0x78
	private bool _hideAllMarkers; //Field offset: 0x80
	private int _index; //Field offset: 0x84

	public Markers3DUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, INow now, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__18_0() { }

	private void AddMarkers() { }

	private ValueTuple<Marker3DUpdater, IDisposable, Marker3DView> CreateMarker(Marker3DModel model) { }

	private void RemoveMarkers() { }

	public override void Update() { }

	private void UpdateMarkers() { }

	private void UpdateVisibility() { }

}

