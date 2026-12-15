namespace Game.Battle.Ui.HUD.Compass;

public class CompassMarkersViewsUpdater : IUpdater
{
	private readonly CompassView _compassView; //Field offset: 0x10
	private readonly CompassMarkersModel _markersModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly Dictionary<CompassMarkerModel, IDisposableContent`1<CompassMarkerView>> _markers; //Field offset: 0x28
	private readonly PooledLoadedComponentContent<CompassMarkerView> _alarmMarkerContent; //Field offset: 0x30
	private readonly PooledLoadedComponentContent<CompassMarkerView> _partyMarkerContent; //Field offset: 0x38
	private readonly ColorPartyViewDescription _partyColor; //Field offset: 0x40
	private readonly PaletteColor _singlePlayerMarkerColor; //Field offset: 0x48
	private readonly MarkerFadeByTimerViewDescription _markerFadeByTimerViewDescription; //Field offset: 0x50

	public CompassMarkersViewsUpdater(CompassView compassView, CompassMarkersModel markersModel, BattleScreenContent battleScreenContent, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	private float GetAlpha(CompassMarkerModel model) { }

	public override void Update() { }

	private void UpdateAdded() { }

	private void UpdateMarkersViews() { }

	private void UpdateRemoved() { }

}

