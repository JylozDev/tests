namespace Game.Battle.Markers;

public class LootContainerMarkersUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly MarkerViewDescriptions _markerDescriptions; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly MarkersModel _markersModel; //Field offset: 0x28
	private readonly Markers3DModel _markers3DModel; //Field offset: 0x30
	private readonly Marker3DTimerModel _marker3DModel; //Field offset: 0x38
	private readonly DefaultMarkerModel _markerModel; //Field offset: 0x40
	private readonly Transform _viewTransform; //Field offset: 0x48
	private readonly long _startTs; //Field offset: 0x50
	private readonly float _markersSwitchDistanceSqr; //Field offset: 0x58
	private Nullable<Boolean> _isShowMarker3D; //Field offset: 0x5C

	public LootContainerMarkersUpdater(BattleModel battleModel, Transform viewTransform, float markersSwitchDistanceSqr, long startTs, MarkerViewDescriptions markerDescriptions, DefaultMarkerModel markerModel, Marker3DTimerModel marker3DModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	private void ShowMarker() { }

	private void ShowMarker3D() { }

	private void TryAddMarker(Marker3DModel marker3DModel) { }

	private void TryRemoveMarker(Marker3DModel marker3DModel) { }

	public override void Update() { }

}

