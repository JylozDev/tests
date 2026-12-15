namespace Game.Locations.BuildingDifficulty;

public class MapBuildingViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public BattleModel battleModel; //Field offset: 0x10
		public MapBuildingViewUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal bool <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_1
	{
		public LocationBuildingDescription buildingDescription; //Field offset: 0x10
		public ISetNow now; //Field offset: 0x18
		public long theftMarkerFadeDuration; //Field offset: 0x20
		public <>c__DisplayClass7_0 CS$<>8__locals1; //Field offset: 0x28

		public <>c__DisplayClass7_1() { }

		internal bool <.ctor>b__1() { }

	}

	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x10
	private readonly IBuildingMapMarkerModel _defaultMarker; //Field offset: 0x18
	[CanBeNull]
	private readonly IBuildingMapMarkerModel _raidedMarker; //Field offset: 0x20
	private readonly Func<Boolean> _isRaidFunc; //Field offset: 0x28
	private bool _isRaided; //Field offset: 0x30
	private bool _wasHighlighted; //Field offset: 0x31
	private long _raidedUntilTs; //Field offset: 0x38

	public MapBuildingViewUpdater(BattleModel battleModel, BattleModeDescription battleMode, MapBuildingView mapBuildingView, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void AddMarkers() { }

	private bool IsHighlightedWithFadeGrace(HighlightedBuildingsModel highlightedBuildingsModel, LocationBuildingDescription buildingDescription, INow now, long fadeDuration) { }

	private bool IsRaided() { }

	private void RemoveMarkers() { }

	public override void Update() { }

	private void UpdateMarker(bool markerState) { }

}

