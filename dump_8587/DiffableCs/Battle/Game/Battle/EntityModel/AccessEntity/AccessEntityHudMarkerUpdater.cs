namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityHudMarkerUpdater : IUpdater
{
	private readonly MarkersModel _markersModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly HighlightedBuildingsModel _highlightedBuildingsModel; //Field offset: 0x20
	private readonly LocationBuildingDescription _building; //Field offset: 0x28
	private readonly MapBuildingView _mapBuildingView; //Field offset: 0x30
	private readonly AABB _buildingAABB; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x50
	private readonly long _theftMarkerFadeDuration; //Field offset: 0x58
	private IMarkerModel _defaultMarker; //Field offset: 0x60
	private TimerAlphaMarkerModel _fadingMarker; //Field offset: 0x68
	private bool _wasHighlighted; //Field offset: 0x70
	private long _fadingMarkerEndTs; //Field offset: 0x78

	public AccessEntityHudMarkerUpdater(BattleModel battleModel, LocationBuildingDescription building, MapBuildingView mapBuildingView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__12_0() { }

	private void RemoveDefaultMarker() { }

	private void RemoveFadingMarker() { }

	public override void Update() { }

}

