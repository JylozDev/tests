namespace Game.Battle.Markers.Markers3D.View;

public class IconBlockRaidMarker3DView : Marker3DView
{
	[SerializeField]
	private StateGroup _markerState; //Field offset: 0x30
	[SerializeField]
	private TimerMarker3DViewComponent _raidedTimer; //Field offset: 0x38
	[SerializeField]
	private TimerMarker3DViewComponent _unRaidedTimer; //Field offset: 0x40

	public IconBlockRaidMarker3DView() { }

	protected virtual void ResetContent() { }

	public void SetMarkerState(RaidMarkerType markerType, long timerTs = 0) { }

}

